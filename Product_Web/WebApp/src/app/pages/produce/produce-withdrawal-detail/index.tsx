import { MdOutlineEdit, MdOutlineSearch, PageHelmet } from '@/components';
import { Card, Stack } from '@mui/material';
import SearchArea from '@/components/search-area/SearchArea';
import { useTheme } from '@mui/material';
import { AutocompleteOption, FilterCriteria } from '@/@types';
import { ButtonGroupItem } from '@/components/search-area/ButtonGroupSearch';
import { toast } from 'react-toastify';
import AddOutlinedIcon from '@mui/icons-material/AddOutlined';
import { FieldValues } from 'react-hook-form';
import { generateSelectSectionOptions, SearchSection } from '@/components/search-area';
import stockWithdrawalService from '@/api/services/produceWithdrawalDetailService';
import { ProduceWithdrawalDetailAddModal, ProduceWithdrawalDetailEditModal } from './components';
import useFetchControl from '@/api/hooks/useFetchControl';
import { MRT_PaginationState } from 'material-react-table';
import { MoldModalState } from '@/@types/components/modal';
import HDSViewTablePaginated, { getTableColumns } from '@/components/ui/HDSViewTablePaginated';
import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { useTranslation } from 'react-i18next';

export interface ListSelectOptionUpsert {
  productOptions: AutocompleteOption[];
  woOptions: AutocompleteOption[];
}
export interface ListDataOptionUpsert {
  wo: string;
  productCode: string;
}
const ProduceWithdrawalDetailPage = () => {
  const theme = useTheme();
  const { t, i18n } = useTranslation();
  const [pagination, setPagination] = useState<MRT_PaginationState>({
    pageIndex: 0,
    pageSize: 10,
  });
  const [selectedEntityId, setSelectedEntityId] = useState<string | null>(null);
  const [modalState, setModalState] = useState<MoldModalState>({
    isUploadOpen: false,
    isAddOpen: false,
    isEditOpen: false,
    isAdvancedSearchOpen: false,
  });

  const [listOption, setListOption] = useState<ListSelectOptionUpsert>({
    productOptions: [],
    woOptions: [],
  });
  const [valueOption, setValueOption] = useState<ListDataOptionUpsert>({
    wo: '',
    productCode: '',
  });

  //```````````````````````````View``````````````````````````````````````//
  const { data: tableConfig, refetch: refreshTableConfig } = useFetchControl('ProduceWithdrawalDetail');
  const tableColumns = getTableColumns(tableConfig);

  //```````````````````````````Search``````````````````````````````````````//
  const [searchCriteria, setSearchCriteria] = useState<FilterCriteria>({});

  const {
    data: dataSource,
    refetch: refreshDataSource,
    isLoading,
  } = useQuery({
    queryKey: ['stock-withdrawal-list', pagination.pageIndex, pagination.pageSize],
    queryFn: () => stockWithdrawalService.search(searchCriteria, pagination.pageIndex, pagination.pageSize),
    placeholderData: keepPreviousData,
    enabled: true,
  });
  const toggleModal = (modalKey: keyof MoldModalState, isOpen: boolean) => {
    setModalState((prev) => ({ ...prev, [modalKey]: isOpen }));
  };

  const handleOpenUpsertAddModal = async (mode: string) => {
    const stockWithdrawal = await stockWithdrawalService.getDetail(mode);
    toggleModal('isAddOpen', true);
    setListOption((prev) => ({
      ...prev,
      productOptions: stockWithdrawal.productCombobox as AutocompleteOption[],
      woOptions: stockWithdrawal.woCombobox as AutocompleteOption[],
    }));
  };

  const handleOpenUpsertEditModal = async (mode: string) => {
    const stockWithdrawal = await stockWithdrawalService.getDetail(mode || '0');
    toggleModal('isEditOpen', true);
    setValueOption((prev) => ({
      ...prev,
      wo: stockWithdrawal.wo as string,
      productCode: stockWithdrawal.productCode as string,
    }));
  };
  // const handleOpenUpsertModal = async (mode: string) => {
  //   const productProcess = await stockWithdrawalService.getDetail(mode || '0');
  //   toggleModal(productProcess.woCombobox ? 'isAddOpen' : 'isEditOpen', true);
  //   setSelectedEntityId(productProcess.id as string);
  //   setListOption((prev) => ({
  //     ...prev,
  //     productOptions: productProcess.productCombobox as AutocompleteOption[],
  //     woOptions: productProcess.woCombobox as AutocompleteOption[],
  //   }));
  //   setValueOption((prev) => ({
  //     ...prev,
  //     wo: productProcess.wO as string,
  //     productCode: productProcess.productCode as string,
  //   }));
  // };

  const buttonGroup: ButtonGroupItem[] = [
    {
      children: 'Tìm kiếm',
      color: 'primary',
      startIcon: <MdOutlineSearch fontSize="small" />,
      onClick: () => toggleModal('isAdvancedSearchOpen', true),
    },
    {
      children: 'Thêm mới',
      color: 'primary',
      startIcon: <AddOutlinedIcon fontSize="small" />,
      onClick: () => handleOpenUpsertAddModal('0'),
    },
  ];
  const handleUpsert = async (data: FieldValues) => {
    const response = await stockWithdrawalService.upsert({ ...data, id: selectedEntityId || '0' });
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
      <PageHelmet page="Nhập thực tế trích rút" />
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
            // hasSelection
            loading={isLoading}
            columns={tableColumns}
            dataSource={dataSource}
            actionButtons={[
              {
                label: 'Edit',
                icon: <MdOutlineEdit />,
                onClick: (id: string) => handleOpenUpsertEditModal(id),
                color: theme.palette.primary.main,
              },
            ]}
          />
        </Card>
        {/* <HdsManualDialog
          open={openModal.edit || openModal.add}
          onOk={handleUpsert}
          title={stockWithdrawalId ? 'Chỉnh sửa' : 'Thêm mới'}
          okVisible={true}
          onCancel={() => {
            setProduceWithdrawalDetailId(null);
            setControlForm([]);
            setOpenModal((prev) => ({ ...prev, add: false, edit: false }));
          }}
          fields={controlForm}
          maxWidth="md"
        /> */}

        {modalState.isAddOpen && (
          <ProduceWithdrawalDetailAddModal
            listOption={listOption}
            setListOption={setListOption}
            handleUpsert={handleUpsert}
            title="Thêm mới"
            open={true}
            onClose={() => toggleModal('isAddOpen', false)}
          />
        )}

        {modalState.isEditOpen && (
          <ProduceWithdrawalDetailEditModal
            valueOption={valueOption}
            handleUpsert={handleUpsert}
            title="Chỉnh sửa"
            open={true}
            onClose={() => toggleModal('isEditOpen', false)}
          />
        )}
      </Stack>
    </>
  );
};

export default ProduceWithdrawalDetailPage;
