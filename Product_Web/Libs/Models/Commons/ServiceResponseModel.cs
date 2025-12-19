namespace Libs.Models.Commons
{
    public class ServiceResponseModel
    {
        private const string Success = "Success";
        private const string Exception = "Exception";

        public int ResponseCode { get; set; }
        public string Message { get; set; }
        public string DevMessage { get; set; }
        public object Data { get; set; }

        public ServiceResponseModel()
        {
            this.ResponseCode = 200;
            this.Message = Success;
        }

        public virtual ServiceResponseModel OnSuccess(object data = null, int responseCode = 200, string message = Success)
        {
            this.ResponseCode = responseCode;
            this.Message = message;
            this.Data = data;
            return this;
        }

        public virtual ServiceResponseModel OnException(int responseCode = 1000, string message = Exception, string devMessage = "", object data = null)
        {
            this.ResponseCode = responseCode;
            this.Message = message;
            this.DevMessage = devMessage;
            this.Data = data;
            return this;
        }
    }
}
