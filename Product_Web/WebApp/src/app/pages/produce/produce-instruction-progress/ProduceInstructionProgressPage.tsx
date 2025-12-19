import { useEffect, useMemo } from 'react'
import { Card, Stack, useTheme } from '@mui/material'
import { useTranslation } from 'react-i18next'
import { HdsAdvancedSearchModal } from '@/shared/components'
import { format, subDays } from 'date-fns'

import {
  ButtonGroupItem,
  SearchArea,
  SearchSection,
} from '@/shared/components/business'
import {
  PageHelmet,
  HDSTablePaginated,
  mapTableConfigToUi,
} from '@/shared/components/ui'

import {
  useModals,
  usePagination,
  useSearch,
} from '@/shared/hooks/useSimpleState'
import { MdOutlineSearch } from 'react-icons/md'
import { keepPreviousData, useQuery } from '@tanstack/react-query'
import commonService from '../../../../shared/api/services/commonService.ts'
import { SCREEN_CODES } from '@shared/constants'
import useFetchControl from '@shared/hooks/useFetchControl.ts'
import { generateSelectSectionOptions } from '@shared/utils'
import { FiPackage, FiBarChart2 } from 'react-icons/fi'
import { GetCellStyles } from '@shared/components/ui/Table/HDSTablePaginated.tsx'
import ProduceInstructionProgressDetail from './components/ProduceInstructionProgressDetail.tsx'
import ProduceInstructionProgressDetailProduceIn from './components/ProduceInstructionProgressDetailProduceIn.tsx'
import produceInstructionProgressService from '@/shared/api/services/produceInstructionProgressService.ts'

const ProduceInstructionProcess = () => {
  const { t, i18n } = useTranslation()
  const theme = useTheme()
  const screenCode = SCREEN_CODES.PRODUCE.INSTRUCTION_PROGRESS
  const modals = useModals()
  const pagination = usePagination()
  const search = useSearch()
  const [
    produceInstructionProgressDetail,
    setProduceInstructionProgressDetail,
  ] = useState<Record<string, unknown>[]>([])
  const [
    produceInstructionProgressDetailProduceIn,
    setProduceInstructionProgressDetailProduceIn,
  ] = useState<Record<string, unknown>[]>([])
  const [modalState, setModalState] = useState<Record<string, boolean>>({})
  const toggleModal = (key: string, isOpen: boolean) => {
    setModalState(prev => ({ ...prev, [key]: isOpen }))
  }
  const { data: tableConfig, refetch: refreshTableConfig } =
    useFetchControl(screenCode)
  const defaultStartDate = format(subDays(new Date(), 30), 'yyyy-MM-dd')
  const defaultEndDate = format(new Date(), 'yyyy-MM-dd')
  const defaultSearch = {
    ItemCode1: 'startDate',
    Negation1: 'false',
    Comparison1: 'Equal',
    ItemValue1: defaultStartDate,

    ItemCode2: 'endDate',
    Negation2: 'false',
    Comparison2: 'Equal',
    ItemValue2: defaultEndDate,
  }
  useEffect(() => {
    search.setCriteria(defaultSearch)
  }, [])
  useEffect(() => {
    search.setCriteria({
      ItemCode1: 'startDate',
      Negation1: 'false',
      Comparison1: 'Equal',
      ItemValue1: defaultStartDate,

      ItemCode2: 'endDate',
      Negation2: 'false',
      Comparison2: 'Equal',
      ItemValue2: defaultEndDate,
    })
  }, [])

  // useEffect(() => {
  //   search.setCriteria({
  //     ItemCode1: 'StartDate',
  //     ItemValue1: defaultStartDate,
  //     ItemCode2: 'EndDate',
  //     ItemValue2: defaultEndDate,
  //   })
  // }, [])

  // React Query hooks
  const {
    data: dataSource,
    isLoading,
    refetch: refreshDataSource,
  } = useQuery({
    queryKey: ['search'],
    queryFn: () =>
      commonService.search(
        screenCode,
        search.criteria,
        pagination.pagination.pageIndex,
        pagination.pagination.pageSize
      ),
    placeholderData: keepPreviousData,
    enabled: true,
    gcTime: 0,
  })

  const tableColumns = useMemo(
    () => mapTableConfigToUi(tableConfig?.tableConfig),
    [tableConfig]
  )

  //```````````````````````````SearchArea``````````````````````````````````````//
  const actionButtons: ButtonGroupItem[] = [
    {
      children: t('button.search'),
      color: 'primary',
      startIcon: <MdOutlineSearch fontSize='small' />,
      onClick: () => modals.open('advancedSearch'),
    },
  ]
  const handleOpenDetailModal = async (rowData: Record<string, unknown>) => {
    const response = await produceInstructionProgressService.getDataDetail(
      rowData.woNo as string
    )
    setProduceInstructionProgressDetail(response)
    toggleModal('isDetailOpen', true)
  }

  const handleOpenDetailProduceInModal = async (
    rowData: Record<string, unknown>
  ) => {
    const produceInstructionProgressDetailProduceIn =
      await produceInstructionProgressService.getProduceInDetail(
        rowData.woNo as string
      )
    setProduceInstructionProgressDetailProduceIn(
      produceInstructionProgressDetailProduceIn
    )
    toggleModal('isDetailOpenProduceIn', true)
  }

  useEffect(() => {
    refreshTableConfig()
  }, [i18n.language])

  useEffect(() => {
    refreshDataSource()
  }, [search.criteria])
  const getCellStyles: GetCellStyles = (
    columnId: string,
    rowData: Record<string, unknown>
  ) => {
    const endQty = Number(rowData.endQty?.toString().replace(/,/g, '') || '0')
    const stockMin = Number(
      rowData.quantityStockMin?.toString().replace(/,/g, '') || '0'
    )
    const stockMax = Number(
      rowData.quantityStockMax?.toString().replace(/,/g, '') || '0'
    )
    if (columnId === 'endQty' && (endQty < stockMin || endQty > stockMax)) {
      return { backgroundColor: 'error.main', color: 'white' }
    }
    return { backgroundColor: 'inherit', color: 'inherit' }
  }

  const getRowStyle = (rowData: Record<string, unknown>) => {
    const finishRateStr =
      typeof rowData.finishRate === 'string' ? rowData.finishRate : ''
    const percentage = finishRateStr.split('%')[0]
      ? Number(finishRateStr.split('%')[0])
      : 0

    if (0 < percentage && percentage < 100) {
      return { backgroundColor: '#fff3cd' }
    }

    if (percentage >= 100) {
      return { backgroundColor: '#c3e6cb' }
    }
    return {}
  }
  return (
    <>
      <PageHelmet title='Master sản phẩm' />
      <Stack spacing={3}>
        <SearchArea
          searchSection={
            <SearchSection
              setPagination={pagination.setPagination}
              setSearchCriteria={search.setCriteria}
              selectOptions={generateSelectSectionOptions(tableColumns)}
              fields={[
                {
                  label: 'Ngày bắt đầu',
                  property: 'startDate',
                  value: defaultStartDate,
                  type: 'date',
                  width: '250',
                  required: true,
                },
                {
                  label: 'Ngày kết thúc',
                  property: 'endDate',
                  value: defaultEndDate,
                  type: 'date',
                  width: '250',
                  required: true,
                },
              ]}
            />
          }
          buttonGroup={actionButtons}
        />
        <Card variant='outlined' sx={{ px: 3 }}>
          <HDSTablePaginated
            getCellStyles={getCellStyles}
            getRowStyle={getRowStyle}
            pagination={pagination.pagination}
            setPagination={pagination.setPagination}
            loading={isLoading}
            columns={tableColumns}
            dataSource={dataSource}
            actionButtons={[
              {
                label: 'Chi tiết tiến độ theo từng sản phẩm',
                icon: <FiBarChart2 />,
                onClick: (id: string, rowData?: Record<string, unknown>) =>
                  handleOpenDetailModal(rowData),
                color: theme.palette.primary.main,
              },
              {
                label: 'Chi tiết nhập thực tế sản xuất',
                icon: <FiPackage />,
                onClick: (id: string, rowData?: Record<string, unknown>) =>
                  handleOpenDetailProduceInModal(rowData),
                color: theme.palette.primary.main,
              },
            ]}
          />
        </Card>
        <ProduceInstructionProgressDetail
          listData={produceInstructionProgressDetail}
          title='Chi tiết tiến độ theo từng sản phẩm'
          open={modalState['isDetailOpen']}
          onClose={() => toggleModal('isDetailOpen', false)}
        />
        <ProduceInstructionProgressDetailProduceIn
          listData={produceInstructionProgressDetailProduceIn}
          title='Chi tiết nhập thực tế sản xuất'
          open={modalState['isDetailOpenProduceIn']}
          onClose={() => toggleModal('isDetailOpenProduceIn', false)}
        />
        <HdsAdvancedSearchModal
          setSearchCriteria={search.setCriteria}
          listItem={tableColumns}
          isOpen={modals.isOpen('advancedSearch')}
          onClose={() => modals.close('advancedSearch')}
        />
      </Stack>
    </>
  )
}

export default ProduceInstructionProcess
