import { MdDelete, MdOutlineEdit, MdOutlineSearch, PageHelmet } from '@/components';
import { Card, Stack } from '@mui/material';
import SearchArea from '@/components/search-area/SearchArea';
import FileDownloadOutlinedIcon from '@mui/icons-material/FileDownloadOutlined';
import FileUploadOutlinedIcon from '@mui/icons-material/FileUploadOutlined';
import { useTheme } from '@mui/material';
import { ACTIONS, AutocompleteOption, FilterCriteria } from '@/@types';
import { ButtonGroupItem } from '@/components/search-area/ButtonGroupSearch';
import AddOutlinedIcon from '@mui/icons-material/AddOutlined';
import ArrowForwardIcon from '@mui/icons-material/ArrowForward';
import { downloadFileFromBase64, fileToBase64, parseNumber, showSweetAlert } from '@/utils';
import FileUploadModal from '@/components/modals/FileUploadModal';
import { toast } from 'react-toastify';
import { FieldValues, useForm } from 'react-hook-form';
import { generateSelectSectionOptions, SearchSection } from '@/components/search-area';
import saleOutService from '@/api/services/saleOutService';
import HdsManualDialog, { generateFormFields, HdsField } from '@/components/modals/HdsManualDialog';
import PAGE_ROUTES from '@/constants/routes/page';
import useFetchControl from '@/api/hooks/useFetchControl';
import { useTranslation } from 'react-i18next';
import { MRT_PaginationState } from 'material-react-table';
import { MoldModalState } from '@/@types/components/modal';
import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { HDSViewTablePaginated } from '@/components/ui';
import { getTableColumns } from '@/components/ui/HDSViewTablePaginated';

export interface ListSelectOptionUpsert {
  productOptions: AutocompleteOption[];
  woOptions: AutocompleteOption[];
}

const SaleOutPage = () => {
  const theme = useTheme();
  const navigate = useNavigate();
  const screenCode = PAGE_ROUTES.SALE.SALE_OUT.screenCode;
  const hasPermission = usePermissionStore((state) => state.hasPermission);
  const { t, i18n } = useTranslation();
  const [pagination, setPagination] = useState<MRT_PaginationState>({
    pageIndex: 0,
    pageSize: 10,
  });

  const [formFields, setFormFields] = useState<HdsField[]>([]);
  const [selectedEntityId, setSelectedEntityId] = useState<string | null>(null);
  const [modalState, setModalState] = useState<MoldModalState>({
    isUploadOpen: false,
    isAddOpen: false,
    isEditOpen: false,
    isAdvancedSearchOpen: false,
  });
  const { data: tableConfig, refetch: refreshTableConfig } = useFetchControl(screenCode);
  const tableColumns = getTableColumns(tableConfig);

  const [searchCriteria, setSearchCriteria] = useState<FilterCriteria>({});
  const {
    data: dataSource,
    refetch: refreshDataSource,
    isLoading,
  } = useQuery({
    queryKey: ['sale-out-list', pagination.pageIndex, pagination.pageSize],
    queryFn: () => saleOutService.search(searchCriteria, pagination.pageIndex, pagination.pageSize),
    placeholderData: keepPreviousData,
    enabled: true,
  });

  const toggleModal = (modalKey: keyof MoldModalState, isOpen: boolean) => {
    setModalState((prev) => ({ ...prev, [modalKey]: isOpen }));
  };
  const externalForm = useForm();

  const handleDownloadTemplate = async () => {
    const base64 = await saleOutService.downloadTemplate();
    downloadFileFromBase64(base64, 'saleOut.xlsx');
  };

  const handleUploadFile = async (selectedFile: File | null) => {
    if (selectedFile) {
      const base64Data = await fileToBase64(selectedFile);
      const response = await saleOutService.uploadFile(base64Data);
      if (response.success) {
        refreshDataSource();
        toggleModal('isUploadOpen', false);
        toast.success(t('message.upload_file_success'));
      }
    }
  };

  const calculateAmount = () => {
    const quantity = parseNumber(externalForm.getValues('quantityReal'));
    const price = parseNumber(externalForm.getValues('price'));
    if (quantity && price) {
      externalForm.setValue('amount', quantity * price);
    }
  };

  const onChangeLocation = async () => {
    const warehouse = externalForm.getValues('warehouseCode');
    const location = await saleOutService.getLocation(warehouse);
    setFormFields((prev) =>
      prev.map((x) => {
        if (x.property === 'locationCode') {
          return {
            ...x,
            options: location,
          };
        }
        return x;
      }),
    );
  };

  const openUpsertModal = async (id?: string) => {
    const detail = await saleOutService.getDetail(id || '0');
    setSelectedEntityId(detail.id as string);
    const fields = detail.id ? tableConfig?.listColumnUpdate : tableConfig?.listColumnInsert;
    const mappedFields = generateFormFields(fields || [], detail).map((field) => {
      let onChange;

      if (field.property === 'warehouseCode') {
        onChange = onChangeLocation;
      }

      return {
        ...field,
        onInput: field.property === 'price' || field.property === 'quantity' ? calculateAmount : undefined,
        onChange,
      }
    });
    setFormFields(mappedFields as unknown as HdsField[]);
    toggleModal(detail.id ? 'isEditOpen' : 'isAddOpen', true);
  };

  const buttonGroup: ButtonGroupItem[] = [
    {
      children: t('button.search'),
      color: 'primary',
      startIcon: <MdOutlineSearch fontSize="small" />,
      onClick: () => toggleModal('isAdvancedSearchOpen', true),
    },
    {
      children: t('button.add'),
      color: 'primary',
      hidden: !hasPermission(screenCode, ACTIONS.Add),
      startIcon: <AddOutlinedIcon fontSize="small" />,
      onClick: () => openUpsertModal(),
    },
    {
      children: t('button.download_template'),
      color: 'primary',
      hidden: !hasPermission(screenCode, ACTIONS.DownloadTemplate),
      startIcon: <FileDownloadOutlinedIcon fontSize="small" />,
      onClick: handleDownloadTemplate,
    },
    {
      children: t('button.upload_file'),
      color: 'primary',
      hidden: !hasPermission(screenCode, ACTIONS.UploadData),
      startIcon: <FileUploadOutlinedIcon fontSize="small" />,
      onClick: () => toggleModal('isUploadOpen', true),
    },
    {
      children: t('button.actual_export_list'),
      color: 'primary',
      startIcon: <ArrowForwardIcon fontSize="small" />,
      onClick: () => navigate(PAGE_ROUTES.SALE.SALE_OUT_DETAIL.path),
    },
  ];

  const handleDelete = async (id: string) => {
    showSweetAlert({
      title: t('alert.are_you_sure'),
      text: t('alert.cannot_undo'),
      icon: 'warning',
      confirmButtonText: t('alert.confirm_delete'),
      cancelButtonText: t('alert.cancel_delete'),
      onConfirm: async () => {
        const response = await saleOutService.deleteById(id);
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
  const handleUpsert = async (data: FieldValues) => {
    const response = await saleOutService.upsert({ ...data, id: selectedEntityId || '0' });
    if (response.success) {
      setSelectedEntityId(null);
      refreshDataSource();
      toggleModal(selectedEntityId ? 'isEditOpen' : 'isAddOpen', false);
      toast.success(t('message.save_success'));
    }
  };

  useEffect(() => {
    refreshTableConfig();
  }, [i18n.language]);

  useEffect(() => {
    refreshDataSource();
  }, [searchCriteria]);

  return (
    <>
      <PageHelmet page="Xuất hàng" />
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
            hasSelection
            loading={isLoading}
            columns={tableColumns}
            dataSource={dataSource}
            actionButtons={[
              {
                label: 'Edit',
                icon: <MdOutlineEdit />,
                hidden: !hasPermission(screenCode, ACTIONS.Edit),
                onClick: (id: string) => openUpsertModal(id),
                color: theme.palette.primary.main,
              },
              {
                label: 'Delete',
                icon: <MdDelete />,
                hidden: !hasPermission(screenCode, ACTIONS.Delete),
                onClick: (id: string) => handleDelete(id),
                color: theme.palette.error.main,
              },
            ]}
          />
        </Card>

        <FileUploadModal
          open={modalState.isUploadOpen}
          onCancel={() => toggleModal('isUploadOpen', false)}
          onOk={handleUploadFile}
        />

        <HdsManualDialog
          open={modalState.isEditOpen || modalState.isAddOpen}
          onOk={handleUpsert}
          externalForm={externalForm}
          title={modalState.isEditOpen ? t('dialog.title.edit') : t('dialog.title.add')}
          okVisible
          onCancel={() => {
            setSelectedEntityId(null);
            setFormFields([]);
            toggleModal(selectedEntityId ? 'isEditOpen' : 'isAddOpen', false);
          }}
          fields={formFields}
          maxWidth="md"
        />
      </Stack>
    </>
  );
};

export default SaleOutPage;
