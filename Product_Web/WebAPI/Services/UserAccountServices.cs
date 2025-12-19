using Dapper;
using HD_Helpers;
using HD_WebHelper;
using Libs.Constants;
using Libs.Models.Commons;
using Libs.Models.Login;
using Libs.Models.UserAccount;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Reflection.Metadata;
using System.Security.Cryptography;
using System.Threading.Tasks;
using WebAPI.DataAccess;
using WebAPI.Exceptions;
using WebAPI.Helpers;
using static Libs.Constants.WebApp;

namespace WebAPI.Services
{
    public class UserAccountServices : BaseServices
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly CommonServices _commonService;
        private readonly string templateFilePath = FilePaths.UserAccount;
        private readonly string _screenCode = SCREENS.UserAccount;

        public UserAccountServices(IHttpContextAccessor accesor, ApplicationDbContext dbContext,
            CommonServices commonService, IConfiguration config) : base(accesor, config)
        {
            _dbContext = dbContext;
            _commonService = commonService;
        }

        public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize, int pageIndex)
        {
            await using var connection = new SqlConnection(CONNECTION_STRING);

            var condition = $"UserName != N'{USER_ADMIN}'";
            var listSearch = dictionaryData.ConvertToListSearch();
            var dynamicList = HD_CoreHelper.GetDataSearch(connection, _screenCode, listSearch, condition, pageSize: pageSize, pageIndex: pageIndex);

            return dynamicList;
        }

        public async Task<object> GetDataById(Guid id)
        {
            using var connection = new SqlConnection(CONNECTION_STRING);
            var model = HD_CoreHelper.GetDataDetail(connection, _screenCode, id);
            return model;
        }

        public async Task<int> Upsert(ExpandoObject data)
        {
            await using var connection = new SqlConnection(CONNECTION_STRING);
            await connection.OpenAsync();
            await using var transaction = connection.BeginTransaction();

            HD_CoreHelper.ValidateUpsert(connection, transaction, _screenCode, data, out var dictResults, _userName);

            data.TryGetValue("password", out object objectPassNew);
            data.TryGetValue("passwordConfirm", out object objectPassConfirm);

            string passwordNew = objectPassNew?.ToString() ?? string.Empty;
            string passwordConfirm = objectPassConfirm?.ToString() ?? string.Empty;
            if (passwordNew != passwordConfirm)
            {
                transaction.Rollback();
                throw new HdsException(new Message(400,
                    $"Mật khẩu và Mật khẩu xác nhận chưa trùng khớp. Vui lòng kiểm tra lại."));
            }

            HD_CoreHelper.UpsertData(connection, transaction, _screenCode, dictResults, _userName);

            await transaction.CommitAsync();
            return 0;
        }

        public async Task<string> DownloadTemplate()
        {
            byte[] excelBytes;
            var templateFile = new FileInfo(templateFilePath);
            using (var templatePackage = new ExcelPackage(templateFile))
            {
                ExcelWorksheet worksheet = templatePackage.Workbook.Worksheets[0];
                excelBytes = templatePackage.GetAsByteArray();
            }

            string base64String = Convert.ToBase64String(excelBytes);
            return base64String;
        }

        public async Task<bool> UploadData(string base64String)
        {
            await using var connection = new SqlConnection(CONNECTION_STRING);
            await connection.OpenAsync();
            await using var transaction = connection.BeginTransaction();

            HD_CoreHelper.ValidateUpload(connection, _screenCode, base64String, transaction, out List<SystemOperationUpsert> columns, out List<ExpandoObject> listData, out int rowIndex);
            HD_CoreHelper.UploadData(connection, transaction, _screenCode, columns, listData, _userName);

            await transaction.CommitAsync();
            return true;
        }

        private HashPassword EncryptedPassword(string password, string spice)
        {
            HashPassword hash = new();
            byte[] salt = null;
            if (string.IsNullOrEmpty(spice))
            {
                salt = new byte[128 / 8];
                RandomNumberGenerator.Create().GetBytes(salt);

                hash.Spice = Convert.ToBase64String(salt);
            }
            else
            {
                salt = Convert.FromBase64String(spice);
            }

            string hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: password!,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 100000,
                numBytesRequested: 256 / 8));

            hash.Password = hashed;

            return hash;
        }

        public async Task<ServiceResponseModel> ChangePassword(UserAccountUpdatePasswordModel data)
        {
            StringHelper.TrimAllString(data);
            ServiceResponseModel res = new();

            var account =
                await _dbContext.UserAccounts.FirstOrDefaultAsync(a => a.UserName.ToUpper() == _userName.ToUpper());
            if (account == null)
            {
                throw new HdsException(new Message(400, $"Tài khoản {_userName} không tồn tại tên hệ thống!"));
            }

            if (data.NewPassword != data.ConfirmPassword)
            {
                throw new HdsException(new Message(400,
                    "'Mật khẩu mới' không khớp với 'Xác nhận mật khẩu', vui lòng kiểm tra lại!"));
            }

            HashPassword hashNewPassword = EncryptedPassword(data.OldPassword, account.Spice);
            if (hashNewPassword.Password != account.Password)
            {
                throw new HdsException(new Message(400, "Mật khẩu cũ không chính xác. Vui lòng kiểm tra lại!"));
            }

            HashPassword hashNew = EncryptedPassword(data.NewPassword, string.Empty);
            account.Password = hashNew.Password;
            account.Spice = hashNew.Spice;

            account.UpdatedDateTime = DateTime.Now;
            account.UpdatedBy = _userName;
            account.UpdatedVersionNo += 1;

            _dbContext.UserAccounts.Update(account);

            await _dbContext.SaveChangesAsync();

            return res.OnSuccess();
        }

        public async Task Delete(List<string> ids)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            await connection.OpenAsync();
            await using var transaction = connection.BeginTransaction();
            HD_CoreHelper.ValidateDelete(connection, transaction, _screenCode, ids);
            HD_CoreHelper.DeleteData(connection, _screenCode, ids, transaction);
            await transaction.CommitAsync();
        }

    }
}