import React, { useEffect, useState } from 'react';
import { Box, Divider, Skeleton, Stack, Typography } from '@mui/material';
import { FieldValues, useForm } from 'react-hook-form';
import { Grid2 as Grid } from '@mui/material';
import { HdsDialogWrapper, HdsFormAutocompleteField } from '@/shared/components';
import { AutocompleteOption } from '@/shared/types';

export type PermissionType = {
  screenCode: string;
  groupCode: string;
  actions: string[];
};

export type PermissionModalType = {
  groupCode: string;
  groups: AutocompleteOption[];
  permissions: PermissionType[];
};
type PermissionDialogProps = {
  open: boolean;
  onClose: () => void;
  onOk: (data: PermissionType[]) => void;
  permissionModal: PermissionModalType | null;
};

const ACTIONS = {
  View: 'Xem',
  Add: 'Thêm mới',
  Edit: 'Chỉnh sửa',
  Delete: 'Xóa',
  Permission: 'Phân quyền',
  UpdateData: 'Đồng bộ kiểm kê',
  DownloadTemplate: 'Tải file mẫu',
  UploadData: 'Upload dữ liệu',
  ExportData: 'Xuất dữ liệu',
  Print: 'In',
  Group: 'Nhóm phân quyền',
  ViewDetailQA: 'Danh sách nhập trước QA',
  ViewDetail: 'Danh sách nhập thực tế',
  HistoryProduce: 'Lịch sử chỉ thị sản xuất',
  HistoryOrder: 'Lịch sử đơn hàng',
  ReturnDetail: 'Danh sách thực tế xuất',
  TransferByCommand: 'Chuyển kho theo chỉ thị'
};

const dataUi = [
  {
    screenCode: 'Quản lý đơn đặt hàng từ khách hàng',
    screenKey: 'SaleOrder',
    actions: ['View', 'Add', 'Edit', 'Delete', 'DownloadTemplate', 'UploadData', 'ExportData', 'HistoryOrder'],
  },
  {
    screenCode: 'Quản lý đơn đặt mua nguyên liệu',
    screenKey: 'PurchaseOrder',
    actions: ['View', 'Add', 'Edit', 'Delete', 'DownloadTemplate', 'UploadData', 'ExportData', 'Print', 'HistoryOrder'],
  },
  {
    screenCode: 'Quản lý chỉ thị sản xuất',
    screenKey: 'ProduceInstruction',
    actions: [
      'View',
      'Add',
      'Edit',
      'Delete',
      'DownloadTemplate',
      'UploadData',
      'ExportData',
      'Print',
      'HistoryProduce',
      'TransferByCommand',
    ],
  },
  {
    screenCode: 'Trích rút nguyên liệu',
    screenKey: 'ProduceWithdrawal',
    actions: ['View'],
  },
  {
    screenCode: 'Quản lý lịch sử in tem pallet',
    screenKey: 'PalletPrintHistory',
    actions: [
      'View',
      'Edit',
      'Delete',
      'ReturnDetail',
    ],
  },
  {
    screenCode: 'Chuyển kho theo chỉ thị',
    screenKey: 'ProduceTransfer',
    actions: ['View', 'Edit', 'Delete', 'ViewDetail'],
  },
  {
    screenCode: 'Nhập kho nguyên vật liệu',
    screenKey: 'PurchaseIn',
    actions: [
      'View',
      'Add',
      'Edit',
      'Delete',
      'DownloadTemplate',
      'UploadData',
      'ExportData',
      'ViewDetail',
      'ViewDetailQA',
    ],
  },
  {
    screenCode: 'Nhập kho nguyên vật liệu QA',
    screenKey: 'PurchaseInQADetail',
    actions: [
      'View',
      'Edit',
    ],
  },
  {
    screenCode: 'Xuất trả nguyên vật liệu',
    screenKey: 'PurchaseReturn',
    actions: ['View'],
  },
  {
    screenCode: 'Nhập kho thực tế sản xuất',
    screenKey: 'ProduceIn',
    actions: [
      'View',
      'Add',
      'Edit',
      'Delete',
      'DownloadTemplate',
      'UploadData',
      'ExportData',
      'ViewDetail',
      'ViewDetailQA',
    ],
  },
  {
    screenCode: 'Nhập kho thực tế sản xuất QA',
    screenKey: 'ProduceInDetailQA',
    actions: [
      'View',
      'Edit',
    ],
  },
  {
    screenCode: 'Nhập thực tế trích rút',
    screenKey: 'ProduceWithdrawalDetail',
    actions: ['View', 'Add', 'Edit'],
  },
  {
    screenCode: 'Chuyển kho',
    screenKey: 'StockTransfer',
    actions: ['View', 'Add', 'Edit', 'Delete', 'DownloadTemplate', 'UploadData', 'ViewDetail'],
  },
  {
    screenCode: 'Xuất hàng',
    screenKey: 'SaleOut',
    actions: ['View', 'Add', 'Edit', 'Delete', 'DownloadTemplate', 'UploadData', 'ViewDetail'],
  },
  {
    screenCode: 'Kiểm kê',
    screenKey: 'StockInventory',
    actions: ['View', 'Delete', 'UpdateData'],
  },
  {
    screenCode: 'Tồn kho',
    screenKey: 'StockReportInventory',
    actions: ['View', 'Delete', 'ViewDetail'],
  },
  {
    screenCode: 'Truy vấn nguồn gốc nguyên vật liệu',
    screenKey: 'ProduceRetrieval',
    actions: ['View'],
  },
  {
    screenCode: 'Sản phẩm',
    screenKey: 'MasterItem',
    actions: ['View', 'Add', 'Edit', 'Delete', 'DownloadTemplate', 'UploadData', 'Print'],
  },
  {
    screenCode: 'Định mức nguyên vật liệu(BOM)',
    screenKey: 'MasterBom',
    actions: ['View', 'Add', 'Edit', 'Delete', 'DownloadTemplate', 'UploadData'],
  },
  {
    screenCode: 'Sơ đồ công đoạn sản phẩm',
    screenKey: 'MasterProductProcess',
    actions: ['View', 'Add', 'Edit', 'Delete', 'DownloadTemplate', 'UploadData'],
  },
  {
    screenCode: 'Thời gian sản xuất',
    screenKey: 'MasterProduceTime',
    actions: ['View', 'Add', 'Edit', 'Delete', 'DownloadTemplate', 'UploadData'],
  },
  {
    screenCode: 'Master máy sản xuất',
    screenKey: 'MasterMachine',
    actions: ['View', 'Add', 'Edit', 'Delete', 'DownloadTemplate', 'UploadData'],
  },
  {
    screenCode: 'Trung tâm công việc',
    screenKey: 'MasterWorkCenter',
    actions: ['View', 'Add', 'Edit', 'Delete', 'DownloadTemplate', 'UploadData'],
  },
  {
    screenCode: 'Công đoạn',
    screenKey: 'MasterProcess',
    actions: ['View', 'Add', 'Edit', 'Delete', 'DownloadTemplate', 'UploadData'],
  },
  {
    screenCode: 'Khuôn',
    screenKey: 'MasterMold',
    actions: ['View', 'Add', 'Edit', 'Delete', 'DownloadTemplate', 'UploadData'],
  },
  {
    screenCode: 'Vị trí kho',
    screenKey: 'MasterLocation',
    actions: ['View', 'Add', 'Edit', 'Delete', 'DownloadTemplate', 'UploadData'],
  },
  {
    screenCode: 'Khách hàng/ Nhà cung cấp',
    screenKey: 'MasterCustomerVendor',
    actions: ['View', 'Add', 'Edit', 'Delete', 'DownloadTemplate', 'UploadData'],
  },
  {
    screenCode: 'Đơn giá mua',
    screenKey: 'MasterPurchasePrice',
    actions: ['View', 'Add', 'Edit', 'Delete', 'DownloadTemplate', 'UploadData'],
  },
  {
    screenCode: 'Đơn giá bán',
    screenKey: 'MasterSalePrice',
    actions: ['View', 'Add', 'Edit', 'Delete', 'DownloadTemplate', 'UploadData'],
  },
  {
    screenCode: 'Quản lý tài khoản',
    screenKey: 'SystemAccount',
    actions: ['View', 'Add', 'Edit', 'Delete', 'DownloadTemplate', 'UploadData'],
  },
  {
    screenCode: 'Quản lý phân quyền',
    screenKey: 'SystemGroup',
    actions: ['View', 'Add', 'Edit', 'Delete', 'DownloadTemplate', 'UploadData'],
  },
  {
    screenCode: 'Cấu hình hệ thống',
    screenKey: 'SystemConfig',
    actions: ['View', 'Edit'],
  },
];

const PermissionDialog: React.FC<PermissionDialogProps> = ({ open, onClose, onOk, permissionModal }) => {
  
  const [isLoading, setIsLoading] = useState(true);
  const form = useForm<FieldValues, unknown, undefined>();
  const handleResetModal = () => {
    form.reset();
    setIsLoading(true);
  };
  const [checkboxState, setCheckboxState] = useState<Record<string, boolean>>({});
  useEffect(() => {
    const initialCheckboxState: Record<string, boolean> = {};
    permissionModal?.permissions.forEach(({ screenCode, actions }) => {
      initialCheckboxState[screenCode] = actions.length > 0;
      actions.forEach((action) => {
        initialCheckboxState[`${screenCode}-${action}`] = true;
      });
    });
    form.setValue('groupCode', permissionModal?.groupCode);
    setCheckboxState(initialCheckboxState);
    setTimeout(() => setIsLoading(false), 300);
  }, [permissionModal]);

  const handleParentCheckboxChange = (screenCode: string, checked: boolean) => {
    setCheckboxState((prev) => {
      const updated = { ...prev };
      updated[screenCode] = checked;
      dataUi
        .find((item) => item.screenKey === screenCode)
        ?.actions.forEach((action) => {
          updated[`${screenCode}-${action}`] = checked;
        });

      return updated;
    });
  };

  const handleActionCheckboxChange = (screenCode: string, action: string, checked: boolean) => {
    setCheckboxState((prev) => {
      const updated = { ...prev };
      if (checked) {
        updated[`${screenCode}-${action}`] = true;
        if (action !== 'View') {
          updated[`${screenCode}-View`] = true;
        }
      } else {
        updated[`${screenCode}-${action}`] = false;
      }
      const screenActions = dataUi.find((item) => item.screenKey === screenCode)?.actions || [];
      const hasView = screenActions.includes('View') && updated[`${screenCode}-View`];

      if (!hasView) {
        screenActions.forEach((act) => {
          if (act !== 'View') {
            updated[`${screenCode}-${act}`] = false;
          }
        });
      }
      updated[screenCode] = screenActions.length > 0 && screenActions.some((act) => updated[`${screenCode}-${act}`]);
      return updated;
    });
  };

  const handleSubmit = () => {
    const groupCode = form.getValues('groupCode');
    const dataReq: PermissionType[] = Object.entries(checkboxState)
      .filter(([key, value]) => !key.includes('-') && value)
      .map(([screenCode]) => {
        const actions = Object.entries(checkboxState)
          .filter(([key]) => key.startsWith(`${screenCode}-`) && checkboxState[key])
          .map(([key]) => key.split('-')[1])
          .filter((action): action is string => typeof action === 'string' && action !== undefined);

        return {
          screenCode,
          groupCode,
          actions,
        };
      });
    onOk(dataReq);
  };

  return (
    <HdsDialogWrapper
      open={open}
      title={'Phân Quyền'}
      onClose={() => {
        onClose();
        handleResetModal();
      }}
      onOk={handleSubmit}
      okText="Lưu"
      cancelText="Đóng"
      maxWidth="sm"
    >
      {isLoading && <PermissionSkeleton />}
      <Stack display={isLoading ? 'none' : 'block'} spacing={2}>
        <form onSubmit={form.handleSubmit(handleSubmit)}>
          <HdsFormAutocompleteField
            field={{
              property: 'groupCode',
              label: 'Nhóm người dùng',
              disabled: true,
              value: form.getValues('groupCode'),
              options: permissionModal?.groups,
              type: 'autocomplete',
            }}
            form={form}
          />
        </form>
        <Divider />

        <Grid container spacing={2} paddingX={2}>
          <Grid size={5}>
            <Typography variant="subtitle1">Màn hình</Typography>
          </Grid>
          <Grid size={7}>
            <Typography variant="subtitle1">Thao tác</Typography>
          </Grid>
        </Grid>

        {dataUi.map((permission, index) => (
          <React.Fragment key={index}>
            <Divider />
            <Grid container spacing={2} paddingX={2}>
              <Grid size={5} sx={{ display: 'flex', alignItems: 'start', gap: '5px' }}>
                <input
                  type="checkbox"
                  id={permission.screenKey}
                  checked={checkboxState[permission.screenKey] || false}
                  onChange={(e) => handleParentCheckboxChange(permission.screenKey, e.target.checked)}
                />
                <Typography variant="subtitle2" component="label" htmlFor={permission.screenKey}>
                  {permission.screenCode}
                </Typography>
              </Grid>
              <Grid size={7}>
                <Stack spacing={1}>
                  {permission.actions.map((action, subIndex) => (
                    <Box key={subIndex} sx={{ display: 'flex', alignItems: 'center', gap: '5px' }}>
                      <input
                        type="checkbox"
                        id={`${permission.screenKey}-${action}`}
                        checked={checkboxState[`${permission.screenKey}-${action}`] || false}
                        onChange={(e) => handleActionCheckboxChange(permission.screenKey, action, e.target.checked)}
                      />
                      <Typography component="label" htmlFor={`${permission.screenKey}-${action}`} variant="subtitle2">
                        {ACTIONS[action as keyof typeof ACTIONS]}
                      </Typography>
                    </Box>
                  ))}
                </Stack>
              </Grid>
            </Grid>
          </React.Fragment>
        ))}
      </Stack>
    </HdsDialogWrapper>
  );
};

export default PermissionDialog;

const PermissionSkeleton = () => (
  <Stack spacing={2}>
    {/* Skeleton cho Autocomplete Field */}
    <Skeleton variant="text" width="50%" height={30} />
    <Skeleton variant="rectangular" height={40} />

    <Divider />

    {/* Skeleton cho tiêu đề */}
    <Grid container spacing={2} paddingX={2}>
      <Grid size={5}>
        <Skeleton variant="text" width="60%" />
      </Grid>
      <Grid size={7}>
        <Skeleton variant="text" width="40%" />
      </Grid>
    </Grid>

    {/* Skeleton cho danh sách UI */}
    {[...Array(3)].map((_, index) => (
      <React.Fragment key={index}>
        <Divider />
        <Grid container spacing={2} paddingX={2}>
          <Grid size={5} sx={{ display: 'flex', alignItems: 'center', gap: '5px' }}>
            <Skeleton variant="circular" width={20} height={20} />
            <Skeleton variant="text" width="80%" />
          </Grid>
          <Grid size={7}>
            <Stack spacing={1}>
              {[...Array(5)].map((_, subIndex) => (
                <Box key={subIndex} sx={{ display: 'flex', alignItems: 'center', gap: '5px' }}>
                  <Skeleton variant="circular" width={20} height={20} />
                  <Skeleton variant="text" width="70%" />
                </Box>
              ))}
            </Stack>
          </Grid>
        </Grid>
      </React.Fragment>
    ))}
  </Stack>
);
