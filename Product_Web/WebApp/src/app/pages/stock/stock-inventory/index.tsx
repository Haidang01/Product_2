import { MdDelete, MdOutlineSearch, PageHelmet } from '@/components';
import { Card, Stack } from '@mui/material';
import SearchArea from '@/components/search-area/SearchArea';
import { useTheme } from '@mui/material';
import { ACTIONS, AutocompleteOption, FilterCriteria } from '@/@types';
import { ButtonGroupItem } from '@/components/search-area/ButtonGroupSearch';
import FileUploadOutlinedIcon from '@mui/icons-material/FileUploadOutlined';
import { toast } from 'react-toastify';
import { generateSelectSectionOptions, SearchSection } from '@/components/search-area';
import stockInventoryService from '@/api/services/stockInventoryService';
import HdsManualDialog, { HdsField } from '@/components/modals/HdsManualDialog';
import { showSweetAlert } from '@/utils';
import { FieldValues } from 'react-hook-form';
import useFetchControl from '@/api/hooks/useFetchControl';
import PAGE_ROUTES from '@/constants/routes/page';
import { useTranslation } from 'react-i18next';
import { MRT_PaginationState } from 'material-react-table';
import { MoldModalState } from '@/@types/components/modal';
import HDSViewTablePaginated, { getTableColumns } from '@/components/ui/HDSViewTablePaginated';
import { keepPreviousData, useQuery } from '@tanstack/react-query';

const StockInventoryPage = () => {
  const theme = useTheme();
  const screenCode = PAGE_ROUTES.STOCK.STOCK_INVENTORY.screenCode;
  const hasPermission = usePermissionStore((state) => state.hasPermission);
  const { t, i18n } = useTranslation();
  const [pagination, setPagination] = useState<MRT_PaginationState>({
    pageIndex: 0,
    pageSize: 10,
  });

  const [modalState, setModalState] = useState<MoldModalState>({
    isUploadOpen: false,
    isAddOpen: false,
    isEditOpen: false,
    isAdvancedSearchOpen: false,
    isUpdateInventoryOpen: false,
  });

  const [dateInventoryFormFields, setDateInventoryFormFields] = useState<HdsField[]>([
    {
      label: 'Ngày kiểm kê',
      property: 'inventoryDate',
      value: '',
      type: 'autocomplete',
      placeholder: 'Ngày kiểm kê',
      required: true,
    },
  ]);
  //```````````````````````````View``````````````````````````````````````//
  const { data: tableConfig, refetch: refreshTableConfig } = useFetchControl(screenCode);
  const tableColumns = getTableColumns(tableConfig);

  const [searchCriteria, setSearchCriteria] = useState<FilterCriteria>({});


  const { data: dataSource, refetch: refreshDataSource, isLoading } = useQuery({
    queryKey: ['stock-inventory-list', pagination.pageIndex, pagination.pageSize],
    queryFn: () => stockInventoryService.search(searchCriteria, pagination.pageIndex, pagination.pageSize),
    placeholderData: keepPreviousData,
    enabled: true
  })

  const toggleModal = (modalKey: keyof MoldModalState, isOpen: boolean) => {
    setModalState((prev) => ({ ...prev, [modalKey]: isOpen }));
  };


  const handleOpenUpdateInventory = async () => {
    const { inventoryDates } = await stockInventoryService.getDetail('0');
    setDateInventoryFormFields(prev => prev.map(x => ({ ...x, options: inventoryDates as AutocompleteOption[] })));
    toggleModal('isUpdateInventoryOpen', true);
  };

  const handleUpdateInventory = async (data: FieldValues) => {
    const response = await stockInventoryService.updateInventory(data.inventoryDate);
    if (response.success) {
      toggleModal('isUpdateInventoryOpen', false);
      refreshDataSource();
      toast.success(t('message.inventory_update_success'));
    }
  };

  const handleDelete = async (id: string) => {
    showSweetAlert({
      title: t('alert.are_you_sure'),
      text: t('alert.cannot_undo'),
      icon: 'warning',
      confirmButtonText: t('alert.confirm_delete'),
      cancelButtonText: t('alert.cancel_delete'),
      onConfirm: async () => {
        const response = await stockInventoryService.deleteById(id);
        if (response.success) {
          refreshDataSource();
          toast.success(t('message.delete_success'));
        }
      },
      onCancel: () => {
        return;
      },
    });
  };

  const buttonGroup: ButtonGroupItem[] = [
    {
      children: t('button.search'),
      color: 'primary',
      startIcon: <MdOutlineSearch fontSize="small" />,
      onClick: () => toggleModal('isAdvancedSearchOpen', true),
    },
    {
      children: t("button.inventory_update"),
      color: 'primary',
      startIcon: <FileUploadOutlinedIcon fontSize="small" />,
      onClick: handleOpenUpdateInventory,
    },
  ];


  useEffect(() => {
    refreshTableConfig();
  }, [i18n.language]);

  useEffect(() => {
    refreshDataSource();
  }, [searchCriteria]);

  return (
    <>
      <PageHelmet page="Kiểm kê" />
      <Stack spacing={3}>
        <SearchArea
          searchSection={
            <SearchSection
              setSearchCriteria={setSearchCriteria}
              setPagination={setPagination}
              selectOptions={generateSelectSectionOptions(tableColumns)}
            />
          }
          buttonGroup={buttonGroup}
        />
        <Card variant="outlined" sx={{ px: 3 }}>
          <HDSViewTablePaginated
            pagination={pagination}
            setPagination={setPagination}
            loading={isLoading}
            columns={tableColumns}
            dataSource={dataSource}
            actionButtons={[
              {
                label: 'Delete',
                icon: <MdDelete />,
                hidden: !hasPermission(screenCode, ACTIONS.Delete),
                onClick: (id: string) => handleDelete(id),
                color: theme.palette.error.main,
              },
            ]}
          />
          <HdsManualDialog
            open={modalState.isUpdateInventoryOpen}
            onOk={handleUpdateInventory}
            title={'Cập nhật tồn kho'}
            onCancel={() => toggleModal('isUpdateInventoryOpen', false)}
            fields={dateInventoryFormFields}
            size={1}
            maxWidth="xs"
          />
        </Card>
      </Stack>
    </>
  );
};

export default StockInventoryPage;
