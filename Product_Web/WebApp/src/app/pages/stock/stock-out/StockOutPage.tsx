import { useEffect, useMemo } from 'react'
import {
    Card,
    Stack,
} from '@mui/material'
import {
    MdOutlineSearch,
} from 'react-icons/md'
import FileDownloadOutlinedIcon from '@mui/icons-material/FileDownloadOutlined'
import FileUploadOutlinedIcon from '@mui/icons-material/FileUploadOutlined'
import AddOutlinedIcon from '@mui/icons-material/AddOutlined'
import { toast } from 'sonner'
import { useTranslation } from 'react-i18next'

import {
    generateSelectSectionOptions,
} from '@/shared/utils'
import {
    FileUploadModal,
    HdsManualDialog,
    HdsAdvancedSearchModal,
    PageHelmet,
    HDSTablePaginated,
    mapTableConfigToUi,
} from '@/shared/components'
import {
    ButtonGroupItem,
    SearchArea,
    SearchSection,
} from '@/shared/components/business'
import {
    useModals,
    usePagination,
    useSearch,
    useFormData,
} from '@/shared/hooks/useSimpleState'
import useFetchControl from '@/shared/hooks/useFetchControl'
import { SCREEN_CODES } from '@/shared/constants'
import { useStockOutSearch, useStockOutInitControl } from '@/shared/hooks/queries/master/useStockOutQueries'
import { format, subDays } from 'date-fns'
import { MuiTableColumn } from '@/shared/types'

const StockOutPage = () => {
    const { t, i18n } = useTranslation()
    const screenCode = SCREEN_CODES.STOCK.STOCK_OUT

    const modals = useModals()
    const pagination = usePagination()
    const form = useFormData()

    // Default dates
    const defaultFromDate = useMemo(() => format(subDays(new Date(), 30), 'yyyy-MM-dd'), [])
    const defaultToDate = useMemo(() => format(new Date(), 'yyyy-MM-dd'), [])

    // Initialize search with default date range
    const search = useSearch<Record<string, any>>({
        // ItemCode1: 'fromDate',
        // ItemValue1: defaultFromDate,
        // Negation1: false,
        // ItemCode2: 'toDate',
        // ItemValue2: defaultToDate,
        // Negation2: false,
    })

    // Fetch initial control data
    const { data: initControlData } = useStockOutInitControl()

    const handleDownloadTemplate = async () => toast.success('Chức năng tải file mẫu chưa được hiện thực')
    const handleDownloadTemplatePrintLable = async () => toast.success('Chức năng tải mẫu in nhãn chưa được hiện thực')
    const handleExportReceipt = async () => toast.success('Xuất phiếu xuất: chức năng chưa được hiện thực')
    const handleExportData = async () => toast.success('Xuất dữ liệu: chức năng chưa được hiện thực')
    const handleShowPreDeliveryList = () => modals.open('preDeliveryList')
    const handleCloseForm = () => {
        modals.close('edit')
        modals.close('add')
    }

    const { data: tableConfig, refetch: refreshTableConfig } = useFetchControl(screenCode)
    const tableColumns = useMemo(
        () => mapTableConfigToUi(tableConfig?.tableConfig),
        [tableConfig],
    )

    const [columns, setColumns] = useState<MuiTableColumn[]>([])

    useEffect(() => {
        setColumns(tableColumns || [])
    }, [tableColumns])

    const STOCKOUT_COLUMN_SHOW_MAP: Record<string, string[]> = {
        StockOutSale: ["saleOrderId", "customerId", 'saleDeliveryPlace'],
        StockOutInner: ["produceInstructionId", 'toWarehouseId', 'locationId'],
        StockOutProcessOut: ['vendorId'],
        StockOutPurchaseReturn: ["saleOrderId", "purchaseOrderId", 'vendorId'],
        StockOutDeduct: [],
    }

    // Columns that are always visible regardless of stockOutType
    const COMMON_COLUMN_ACCESSORS: string[] = [
        'stockOutNo',
        'employeeId',
        'stockOutDate',
        'productId',
        'FromWarehouseId',
        'FromLocationId',
        'lotNo',
        'batchNo',
        'quantityPlan',
        'quantityReal',
        'quantityRemaining',
        'quantityCartonPlanned',
        'quantityCartonPrinted',
        'quantityCartonUnPrinted',
        'type',
        'status',
        'numberOutput',
        'departmentId',
        'factoryId',
        'logCreate',
        'logUpdate',
        'updatedVersionNo'
    ]

    const handleTypeChange = useCallback((value: string) => {
        search.setCriteria({ type: value })
        const showList = STOCKOUT_COLUMN_SHOW_MAP[value] || []
        setColumns(() =>
            (tableColumns || []).map(col => {
                if (COMMON_COLUMN_ACCESSORS.includes(col.accessorKey)) {
                    return { ...col, hidden: false }
                }
                if (showList && showList.length > 0) {
                    return { ...col, hidden: !showList.includes(col.accessorKey) }
                }
                return { ...col, hidden: false }
            })
        )
    }, [search, tableColumns])

    useEffect(() => {
        if (initControlData?.stockOutType) {
            handleTypeChange(initControlData.stockOutType as string)
        }
    }, [initControlData])

    const {
        data: dataSource,
        refetch: refreshDataSource,
        isLoading,
    } = useStockOutSearch(
        search.criteria,
        pagination.pagination.pageIndex,
        pagination.pagination.pageSize,
    )

    const actionButtons: ButtonGroupItem[] = [
        {
            children: t('button.search'),
            color: 'primary',
            startIcon: <MdOutlineSearch fontSize="small" />,
            onClick: () => modals.open('advancedSearch'),
        },
        {
            children: t('button.add'),
            color: 'primary',
            startIcon: <AddOutlinedIcon fontSize="small" />,
        },
        {
            children: t('button.edit'),
            color: 'primary',
            startIcon: <AddOutlinedIcon fontSize="small" />,
        },
        {
            buttonLabel: t('button.download_template') || 'Tải mẫu',
            startIcon: <FileDownloadOutlinedIcon fontSize="small" />,
        },
        {
            children: 'Xuất phiếu xuất kho',
            color: 'primary',
            startIcon: <FileDownloadOutlinedIcon fontSize="small" />,
            onClick: handleExportReceipt,
        },
        {
            children: 'Xuất dữ liệu',
            color: 'primary',
            startIcon: <FileDownloadOutlinedIcon fontSize="small" />,
            onClick: handleExportData,
        },
        {
            children: 'In tem',
            color: 'primary',
            startIcon: <FileUploadOutlinedIcon fontSize="small" />,
            onClick: handleShowPreDeliveryList,
        },
    ]

    useEffect(() => {
        refreshTableConfig()
    }, [i18n.language])
    useEffect(() => {
        refreshDataSource()
    }, [search.criteria])

    const searchFields = useMemo(() => [
        {
            label: 'Loại xuất kho',
            property: 'stockOutType',
            value: initControlData?.stockOutType || '',
            type: 'autocomplete' as const,
            width: 250,
            onChange: handleTypeChange,
            options: (initControlData?.stockOutTypeOptions as any[]) || [],
        },
        {
            label: 'Từ ngày',
            property: 'fromDate',
            value: defaultFromDate,
            type: 'date' as const,
            width: 250,
            required: true,
        },
        {
            label: 'Đến ngày',
            property: 'toDate',
            value: defaultToDate,
            type: 'date' as const,
            width: 250,
            required: true,
        },
        {
            label: 'Số xuất kho',
            property: 'stockOutNo',
            value: '',
            type: 'autocomplete' as const,
            width: 250,
            options: (initControlData?.stockOutNoOptions as any[]) || [],
        },
        {
            label: 'Kho',
            property: 'warehouseCode',
            value: initControlData?.warehouseCode || '',
            type: 'autocomplete' as const,
            width: 250,
            options: (initControlData?.warehouseOptions as any[]) || [],
        },
        {
            label: 'Sản phẩm',
            property: 'productCode',
            value: initControlData?.productCode || '',
            type: 'autocomplete' as const,
            width: 250,
            options: (initControlData?.productOptions as any[]) || [],
        },
    ], [initControlData])

    return (
        <>
            <PageHelmet title="Xuất kho" />
            <Stack spacing={3}>
                <SearchArea
                    buttonGroup={actionButtons}
                    searchSection={
                        <SearchSection
                            fields={searchFields}
                            setSearchCriteria={search.setCriteria}
                            setPagination={pagination.setPagination}
                            selectOptions={generateSelectSectionOptions(tableColumns)}
                        />
                    }
                />

                <Card variant="outlined" sx={{ px: 3 }}>
                    <HDSTablePaginated
                        pagination={pagination.pagination}
                        setPagination={pagination.setPagination}
                        loading={isLoading}
                        columns={columns}
                        dataSource={dataSource}
                        actionButtons={[]}
                    />
                </Card>

                <FileUploadModal
                    open={modals.isOpen('upload')}
                    onCancel={() => modals.close('upload')}
                    onOk={async () => {
                    }}
                />

                <FileUploadModal
                    open={modals.isOpen('uploadPrintLabel')}
                    onCancel={() => modals.close('uploadPrintLabel')}
                    onOk={async () => {
                    }}
                />

                <HdsManualDialog
                    onOk={async () => {
                    }}
                    open={modals.isOpen('edit') || modals.isOpen('add')}
                    title={modals.isOpen('edit') ? t('dialog.title.edit') : t('dialog.title.add')}
                    okVisible
                    onCancel={handleCloseForm}
                    fields={form.fields}
                    maxWidth="xl"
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

export default StockOutPage
