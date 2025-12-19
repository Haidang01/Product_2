import React from 'react'
import { useTranslation } from 'react-i18next'

// Dashboard & Main Icons
import HomeIcon from '@mui/icons-material/Home'

// Sale & Purchase Icons
import ShoppingCartIcon from '@mui/icons-material/ShoppingCart'
import ShoppingBagIcon from '@mui/icons-material/ShoppingBag'
import ReceiptIcon from '@mui/icons-material/Receipt'
import LocalShippingIcon from '@mui/icons-material/LocalShipping'

// Production Icons
import BuildIcon from '@mui/icons-material/Build'
import EngineeringIcon from '@mui/icons-material/Engineering'
import TrendingUpIcon from '@mui/icons-material/TrendingUp'
import MoveUpIcon from '@mui/icons-material/MoveUp'
import ListIcon from '@mui/icons-material/List'
import CompareArrowsIcon from '@mui/icons-material/CompareArrows'

// Stock & Inventory Icons
import InventoryIcon from '@mui/icons-material/Inventory'
import AccountTreeIcon from '@mui/icons-material/AccountTree'
import PlaylistAddCheckIcon from '@mui/icons-material/PlaylistAddCheck'
import InsertChartIcon from '@mui/icons-material/InsertChart'

// Report Icons
import AssessmentIcon from '@mui/icons-material/Assessment'
import PrintIcon from '@mui/icons-material/Print'
import SearchIcon from '@mui/icons-material/Search'

// Master Data Icons
import ManageAccountsIcon from '@mui/icons-material/ManageAccounts'
import CategoryIcon from '@mui/icons-material/Category'
import GroupIcon from '@mui/icons-material/Group'
import ErrorIcon from '@mui/icons-material/Error'
import WidgetsIcon from '@mui/icons-material/Widgets'
import ListAltIcon from '@mui/icons-material/ListAlt'
import ViewInArIcon from '@mui/icons-material/ViewInAr'
import BusinessIcon from '@mui/icons-material/Business'
import FactoryIcon from '@mui/icons-material/Factory'
import AccessTimeIcon from '@mui/icons-material/AccessTime'
import PrecisionManufacturingIcon from '@mui/icons-material/PrecisionManufacturing'
import LocationOnIcon from '@mui/icons-material/LocationOn'
import WorkIcon from '@mui/icons-material/Work'
import AttachMoneyIcon from '@mui/icons-material/AttachMoney'
import MoneyIcon from '@mui/icons-material/Money'

// User & System Management Icons
import PeopleIcon from '@mui/icons-material/People'
import PersonIcon from '@mui/icons-material/Person'
import GroupsIcon from '@mui/icons-material/Groups'
import TuneIcon from '@mui/icons-material/Tune'
import SecurityIcon from '@mui/icons-material/Security'
import MenuBookIcon from '@mui/icons-material/MenuBook'
import ScreenSearchDesktopIcon from '@mui/icons-material/ScreenSearchDesktop'
import BookIcon from '@mui/icons-material/Book'
import DataObjectIcon from '@mui/icons-material/DataObject'
import TranslateIcon from '@mui/icons-material/Translate'
import usePermissionStore from '../../../app/store/usePermissionStore'
import { useAuthStore } from '../../../app/store/authStore'
import PAGE_ROUTES from '../../constants/page'
import Inventory2Icon from '@mui/icons-material/Inventory2';

// Constants
const ICON_SIZE = 'small' as const
const NAMESPACE = 'sidebar' as const
const PLACEHOLDER_ROUTE = '#' as const
export interface MenuItem {
  id: string
  label: string
  route: string
  icon?: React.ReactNode
  hasPermission?: boolean
  children?: MenuItem[]
  isDisabled?: boolean
  category?: MenuCategory
}
export enum MenuCategory {
  DASHBOARD = 'dashboard',
  SALE = 'sale',
  PURCHASE = 'purchase',
  PRODUCE = 'produce',
  STOCK = 'stock',
  MASTER = 'master',
  REPORT = 'report',
  USER = 'user',
  SYSTEM = 'system',
}

export const useMenuData = (): MenuItem[] => {
  const { t } = useTranslation()
  const { hasPermission, hasPermissionGroup } = usePermissionStore()
  const userInfo = useAuthStore(state => state.userInfo)
  const isAuthenticated = useAuthStore(state => state.isAuthenticated)
  const isInitialized = useAuthStore(state => state.isInitialized)

  // Debug log để kiểm tra state
  React.useEffect(() => {
    console.log('🔍 MenuData Debug:', {
      isAuthenticated,
      isInitialized,
      userInfo,
      isHdCore: userInfo?.isHdCore,
    })
  }, [isAuthenticated, isInitialized, userInfo])

  return React.useMemo(
    () => [
      {
        id: MenuCategory.DASHBOARD,
        label: t('menu.dashboard', { ns: NAMESPACE }),
        icon: <HomeIcon fontSize={ICON_SIZE} />,
        route: '/dashboard',
        hasPermission: true,
      },
      // SALE - Nhóm bán hàng
      {
        id: MenuCategory.SALE,
        label: t('menu.sale_group', {
          ns: NAMESPACE,
          defaultValue: 'Sale Management',
        }),
        icon: <ShoppingCartIcon fontSize={ICON_SIZE} />,
        route: PLACEHOLDER_ROUTE,
        hasPermission: hasPermissionGroup(PAGE_ROUTES.SALE.ROOT?.screenCode),
        category: MenuCategory.SALE,
        children: [
          {
            id: 'saleOrder',
            label: t('menu.sale_order', { ns: NAMESPACE }),
            route: PAGE_ROUTES.SALE.SALE_ORDER.path,
            icon: <ReceiptIcon fontSize={ICON_SIZE} />,
            hasPermission: hasPermission(
              PAGE_ROUTES.SALE.SALE_ORDER.screenCode
            ),
          },
        ],
      },

      // PURCHASE - Nhóm mua hàng
      {
        id: MenuCategory.PURCHASE,
        label: t('menu.purchase_group', {
          ns: NAMESPACE,
          defaultValue: 'Purchase Management',
        }),
        icon: <ShoppingBagIcon fontSize={ICON_SIZE} />,
        route: PLACEHOLDER_ROUTE,
        hasPermission: hasPermissionGroup(
          PAGE_ROUTES.PURCHASE.ROOT?.screenCode
        ),
        category: MenuCategory.PURCHASE,
        children: [
          {
            id: 'purchaseOrder',
            label: t('menu.purchase_order', { ns: NAMESPACE }),
            route: PAGE_ROUTES.PURCHASE.PURCHASE_ORDER.path,
            icon: <LocalShippingIcon fontSize={ICON_SIZE} />,
            hasPermission: hasPermission(
              PAGE_ROUTES.PURCHASE.PURCHASE_ORDER.screenCode
            ),
          },
        ],
      },

      // PRODUCE - Nhóm sản xuất
      {
        id: MenuCategory.PRODUCE,
        label: t('menu.produce_group', {
          ns: NAMESPACE,
          defaultValue: 'Production Management',
        }),
        icon: <BuildIcon fontSize={ICON_SIZE} />,
        route: PLACEHOLDER_ROUTE,
        hasPermission: hasPermissionGroup(PAGE_ROUTES.PRODUCE.ROOT?.screenCode),
        category: MenuCategory.PRODUCE,
        children: [
          {
            id: 'produceInstruction',
            label: t('menu.produce_instruction', { ns: NAMESPACE }),
            route: PAGE_ROUTES.PRODUCE.PRODUCE_INSTRUCTION.path,
            icon: <EngineeringIcon fontSize={ICON_SIZE} />,
            hasPermission: hasPermission(
              PAGE_ROUTES.PRODUCE.PRODUCE_INSTRUCTION.screenCode
            ),
          },
          {
            id: 'produceInstructionProgress',
            label: t('menu.produce_instruction_progress', { ns: NAMESPACE }),
            route: PAGE_ROUTES.PRODUCE.PRODUCE_INSTRUCTION_PROGRESS.path,
            icon: <TrendingUpIcon fontSize={ICON_SIZE} />,
            hasPermission: hasPermission(
              PAGE_ROUTES.PRODUCE.PRODUCE_INSTRUCTION_PROGRESS.screenCode
            ),
          },
          {
            id: 'produceWithdrawal',
            label: t('menu.produce_withdrawal', { ns: NAMESPACE }),
            route: PAGE_ROUTES.PRODUCE.PRODUCE_WITHDRAWAL.path,
            icon: <MoveUpIcon fontSize={ICON_SIZE} />,
            hasPermission: hasPermission(
              PAGE_ROUTES.PRODUCE.PRODUCE_WITHDRAWAL.screenCode
            ),
          },
          {
            id: 'produceTransfer',
            label: t('menu.produce_transfer', { ns: NAMESPACE }),
            route: PAGE_ROUTES.PRODUCE.PRODUCE_TRANSFER.path,
            icon: <CompareArrowsIcon fontSize={ICON_SIZE} />,
            hasPermission: hasPermission(
              PAGE_ROUTES.PRODUCE.PRODUCE_TRANSFER.screenCode
            ),
          },
          {
            id: 'produceWithdrawalDetail',
            label: t('menu.produce_withdrawal_detail', { ns: NAMESPACE }),
            route: PAGE_ROUTES.PRODUCE.PRODUCE_WITHDRAWAL_DETAIL.path,
            icon: <ListIcon fontSize={ICON_SIZE} />,
            hasPermission: hasPermission(
              PAGE_ROUTES.PRODUCE.PRODUCE_WITHDRAWAL_DETAIL.screenCode
            ),
          },
        ],
      },

      // STOCK - Nhóm kho
      {
        id: MenuCategory.STOCK,
        label: t('menu.stock_group', {
          ns: NAMESPACE,
          defaultValue: 'Stock Management',
        }),
        icon: <InventoryIcon fontSize={ICON_SIZE} />,
        route: PLACEHOLDER_ROUTE,
        hasPermission: hasPermissionGroup(PAGE_ROUTES.STOCK.ROOT?.screenCode),
        category: MenuCategory.STOCK,
        children: [
          {
            id: 'stockIn',
            label: t('menu.stock_in', { ns: NAMESPACE }),
            route: PAGE_ROUTES.STOCK.STOCK_IN.path,
            icon: <Inventory2Icon fontSize={ICON_SIZE} />,
            hasPermission: true,
          },
          {
            id: 'stockOut',
            label: t('menu.stock_out', { ns: NAMESPACE }),
            route: PAGE_ROUTES.STOCK.STOCK_OUT.path,
            icon: <LocalShippingIcon fontSize={ICON_SIZE} />,
            hasPermission: true,
          },
          {
            id: 'warehouseDiagram',
            label: t('menu.warehouse-diagram', { ns: NAMESPACE }),
            route: PAGE_ROUTES.STOCK.WAREHOUSE_DIAGRAM.path,
            icon: <AccountTreeIcon fontSize={ICON_SIZE} />,
            hasPermission: true,
          },
          {
            id: 'stockTransfer',
            label: t('menu.stock_transfer', { ns: NAMESPACE }),
            route: PAGE_ROUTES.STOCK.STOCK_TRANSFER.path,
            icon: <CompareArrowsIcon fontSize={ICON_SIZE} />,
            hasPermission: hasPermission(
              PAGE_ROUTES.STOCK.STOCK_TRANSFER.screenCode
            ),
          },
          {
            id: 'stockInventory',
            label: t('menu.stock_inventory', { ns: NAMESPACE }),
            route: PAGE_ROUTES.STOCK.STOCK_INVENTORY.path,
            icon: <PlaylistAddCheckIcon fontSize={ICON_SIZE} />,
            hasPermission: hasPermission(
              PAGE_ROUTES.STOCK.STOCK_INVENTORY.screenCode
            ),
          },
          {
            id: 'stockReport',
            label: t('menu.stock_report', { ns: NAMESPACE }),
            route: PAGE_ROUTES.STOCK.STOCK_REPORT.path,
            icon: <InsertChartIcon fontSize={ICON_SIZE} />,
            hasPermission: hasPermission(
              PAGE_ROUTES.STOCK.STOCK_REPORT.screenCode
            ),
          },
          {
            id: 'stockFirst',
            label: t('menu.stock_first', { ns: NAMESPACE }),
            route: PAGE_ROUTES.STOCK.STOCK_FIRST.path,
            icon: <InsertChartIcon fontSize={ICON_SIZE} />,
            hasPermission: hasPermission(
              PAGE_ROUTES.STOCK.STOCK_FIRST.screenCode
            ),
          },
        ],
      },

      // REPORT - Nhóm báo cáo
      {
        id: MenuCategory.REPORT,
        label: t('menu.report_group', {
          ns: NAMESPACE,
          defaultValue: 'Reports',
        }),
        icon: <AssessmentIcon fontSize={ICON_SIZE} />,
        route: PLACEHOLDER_ROUTE,
        hasPermission: true,
        category: MenuCategory.REPORT,
        children: [
          {
            id: 'labelPrintHistory',
            label: t('menu.label_print_history', { ns: NAMESPACE }),
            route: PAGE_ROUTES.PRINT_HISTORY.LABEL_PRINT_HISTORY.path,
            icon: <PrintIcon fontSize={ICON_SIZE} />,
            hasPermission: hasPermission(
              PAGE_ROUTES.PRINT_HISTORY.LABEL_PRINT_HISTORY.screenCode
            ),
          },
          {
            id: 'traceability',
            label: t('menu.traceability', { ns: NAMESPACE }),
            route: PAGE_ROUTES.TRACEABILITY.path,
            icon: <SearchIcon fontSize={ICON_SIZE} />,
            hasPermission: hasPermission(PAGE_ROUTES.TRACEABILITY.screenCode),
          },
        ],
      },

      // MASTER - Quản lý dữ liệu cơ bản
      {
        id: MenuCategory.MASTER,
        label: t('menu.master_management', { ns: NAMESPACE }),
        icon: <ManageAccountsIcon fontSize={ICON_SIZE} />,
        hasPermission: hasPermissionGroup(PAGE_ROUTES.MASTER.ROOT.screenCode),
        route: PLACEHOLDER_ROUTE,
        category: MenuCategory.MASTER,
        children: [
          {
            id: 'productType',
            label: t('menu.master.product_type', { ns: NAMESPACE }),
            route: PAGE_ROUTES.MASTER.PRODUCT_TYPE.path,
            icon: <CategoryIcon fontSize={ICON_SIZE} />,
            hasPermission: hasPermission(
              PAGE_ROUTES.MASTER.PRODUCT_TYPE.screenCode
            ),
          },
          {
            id: 'productGroup',
            label: t('menu.master.product_group', { ns: NAMESPACE }),
            route: PAGE_ROUTES.MASTER.PRODUCT_GROUP.path,
            icon: <GroupIcon fontSize={ICON_SIZE} />,
            hasPermission: hasPermission(
              PAGE_ROUTES.MASTER.PRODUCT_GROUP.screenCode
            ),
          },
          {
            id: 'productProcess',
            label: t('menu.master.product_process', { ns: NAMESPACE }),
            route: PAGE_ROUTES.MASTER.PRODUCT_PROCESS.path,
            icon: <GroupIcon fontSize={ICON_SIZE} />,
            hasPermission: hasPermission(
              PAGE_ROUTES.MASTER.PRODUCT_PROCESS.screenCode
            ),
          },
          {
            id: 'error',
            label: t('menu.master.error', { ns: NAMESPACE }),
            route: PAGE_ROUTES.MASTER.ERROR.path,
            icon: <ErrorIcon fontSize={ICON_SIZE} />,
            hasPermission: hasPermission(PAGE_ROUTES.MASTER.ERROR.screenCode),
          },
          {
            id: 'product',
            label: t('menu.master.product', { ns: NAMESPACE }),
            route: PAGE_ROUTES.MASTER.PRODUCT.path,
            icon: <WidgetsIcon fontSize={ICON_SIZE} />,
            hasPermission: hasPermission(PAGE_ROUTES.MASTER.PRODUCT.screenCode),
          },
          {
            id: 'bom',
            label: t('menu.master.bom', { ns: NAMESPACE }),
            route: PAGE_ROUTES.MASTER.BOM.path,
            icon: <ListAltIcon fontSize={ICON_SIZE} />,
            hasPermission: hasPermission(PAGE_ROUTES.MASTER.BOM.screenCode),
          },
          {
            id: 'mold',
            label: t('menu.master.mold', { ns: NAMESPACE }),
            route: PAGE_ROUTES.MASTER.MOLD.path,
            icon: <ViewInArIcon fontSize={ICON_SIZE} />,
            hasPermission: hasPermission(PAGE_ROUTES.MASTER.MOLD.screenCode),
          },
          {
            id: 'customerVendor',
            label: t('menu.master.customer_vendor', { ns: NAMESPACE }),
            route: PAGE_ROUTES.MASTER.VENDOR_CUSTOMER.path,
            icon: <BusinessIcon fontSize={ICON_SIZE} />,
            hasPermission: hasPermission(
              PAGE_ROUTES.MASTER.VENDOR_CUSTOMER.screenCode
            ),
          },
          {
            id: 'factory',
            label: t('menu.master.factory', { ns: NAMESPACE }),
            route: PAGE_ROUTES.MASTER.FACTORY.path,
            icon: <FactoryIcon fontSize={ICON_SIZE} />,
            hasPermission: hasPermission(PAGE_ROUTES.MASTER.FACTORY.screenCode),
          },
          {
            id: 'produceTime',
            label: t('menu.master.produce_time', { ns: NAMESPACE }),
            route: PAGE_ROUTES.MASTER.PRODUCE_TIME.path,
            icon: <AccessTimeIcon fontSize={ICON_SIZE} />,
            hasPermission: hasPermission(
              PAGE_ROUTES.MASTER.PRODUCE_TIME.screenCode
            ),
          },
          {
            id: 'machine',
            label: t('menu.master.machine', { ns: NAMESPACE }),
            route: PAGE_ROUTES.MASTER.MACHINE.path,
            icon: <PrecisionManufacturingIcon fontSize={ICON_SIZE} />,
            hasPermission: hasPermission(PAGE_ROUTES.MASTER.MACHINE.screenCode),
          },
          {
            id: 'location',
            label: t('menu.master.location', { ns: NAMESPACE }),
            route: PAGE_ROUTES.MASTER.LOCATION.path,
            icon: <LocationOnIcon fontSize={ICON_SIZE} />,
            hasPermission: hasPermission(
              PAGE_ROUTES.MASTER.LOCATION.screenCode
            ),
          },
          {
            id: 'workCenter',
            label: t('menu.master.work_center', { ns: NAMESPACE }),
            route: PAGE_ROUTES.MASTER.WORK_CENTER.path,
            icon: <WorkIcon fontSize={ICON_SIZE} />,
            hasPermission: hasPermission(
              PAGE_ROUTES.MASTER.WORK_CENTER.screenCode
            ),
          },
          {
            id: 'purchasePrice',
            label: t('menu.master.purchase_price', { ns: NAMESPACE }),
            route: PAGE_ROUTES.MASTER.PURCHASE_PRICE.path,
            icon: <AttachMoneyIcon fontSize={ICON_SIZE} />,
            hasPermission: hasPermission(
              PAGE_ROUTES.MASTER.PURCHASE_PRICE.screenCode
            ),
          },
          {
            id: 'salePrice',
            label: t('menu.master.sale_price', { ns: NAMESPACE }),
            route: PAGE_ROUTES.MASTER.SALE_PRICE.path,
            icon: <MoneyIcon fontSize={ICON_SIZE} />,
            hasPermission: hasPermission(
              PAGE_ROUTES.MASTER.SALE_PRICE.screenCode
            ),
          },
        ],
      },

      // USER - Quản lý người dụng
      {
        id: MenuCategory.USER,
        label: t('menu.user_management', { ns: NAMESPACE }),
        icon: <PeopleIcon fontSize={ICON_SIZE} />,
        hasPermission: hasPermissionGroup(PAGE_ROUTES.USER.ROOT.screenCode),
        route: PLACEHOLDER_ROUTE,
        category: MenuCategory.USER,
        children: [
          {
            id: 'userAccount',
            label: t('menu.user.user_account', { ns: NAMESPACE }),
            route: PAGE_ROUTES.USER.ACCOUNT.path,
            icon: <PersonIcon fontSize={ICON_SIZE} />,
            hasPermission: hasPermission(PAGE_ROUTES.USER.ACCOUNT.screenCode),
          },
          {
            id: 'userGroup',
            label: t('menu.user.user_group', { ns: NAMESPACE }),
            route: PAGE_ROUTES.USER.GROUP.path,
            icon: <GroupsIcon fontSize={ICON_SIZE} />,
            hasPermission: hasPermission(PAGE_ROUTES.USER.GROUP.screenCode),
          },
          {
            id: 'userConfig',
            label: t('menu.user.user_config', { ns: NAMESPACE }),
            route: PAGE_ROUTES.USER.CONFIG.path,
            icon: <TuneIcon fontSize={ICON_SIZE} />,
            hasPermission: hasPermission(PAGE_ROUTES.USER.CONFIG.screenCode),
          },
        ],
      },

      // SYSTEM - Quản lý hệ thống (chỉ hiện khi isHdCore = true)
      ...(userInfo?.isHdCore
        ? [
            {
              id: MenuCategory.SYSTEM,
              label: t('menu.system_management', { ns: NAMESPACE }),
              icon: <SecurityIcon fontSize={ICON_SIZE} />,
              hasPermission: hasPermissionGroup(
                PAGE_ROUTES.SYSTEM.ROOT.screenCode
              ),
              route: PLACEHOLDER_ROUTE,
              category: MenuCategory.SYSTEM,
              children: [
                {
                  id: 'systemMenu',
                  label: t('menu.system.system_menu', { ns: NAMESPACE }),
                  route: PAGE_ROUTES.SYSTEM.SYSTEM_MENU.path,
                  icon: <MenuBookIcon fontSize={ICON_SIZE} />,
                  hasPermission: hasPermission(
                    PAGE_ROUTES.SYSTEM.SYSTEM_MENU.screenCode
                  ),
                },
                {
                  id: 'systemScreen',
                  label: t('menu.system.system_screen', { ns: NAMESPACE }),
                  route: PAGE_ROUTES.SYSTEM.SYSTEM_SCREEN.path,
                  icon: <ScreenSearchDesktopIcon fontSize={ICON_SIZE} />,
                  hasPermission: hasPermission(
                    PAGE_ROUTES.SYSTEM.SYSTEM_SCREEN.screenCode
                  ),
                },
                {
                  id: 'systemDictionary',
                  label: t('menu.system.system_dictionary', { ns: NAMESPACE }),
                  route: PAGE_ROUTES.SYSTEM.SYSTEM_DICTIONARY.path,
                  icon: <BookIcon fontSize={ICON_SIZE} />,
                  hasPermission: hasPermission(
                    PAGE_ROUTES.SYSTEM.SYSTEM_DICTIONARY.screenCode
                  ),
                },
                {
                  id: 'systemConstant',
                  label: t('menu.system.system_constant', { ns: NAMESPACE }),
                  route: PAGE_ROUTES.SYSTEM.SYSTEM_CONSTANT.path,
                  icon: <DataObjectIcon fontSize={ICON_SIZE} />,
                  hasPermission: hasPermission(
                    PAGE_ROUTES.SYSTEM.SYSTEM_CONSTANT.screenCode
                  ),
                },
                {
                  id: 'systemTranslate',
                  label: t('menu.system.system_translate', { ns: NAMESPACE }),
                  route: PAGE_ROUTES.SYSTEM.SYSTEM_TRANSLATE.path,
                  icon: <TranslateIcon fontSize={ICON_SIZE} />,
                  hasPermission: hasPermission(
                    PAGE_ROUTES.SYSTEM.SYSTEM_TRANSLATE.screenCode
                  ),
                },
              ],
            },
          ]
        : []),
    ],
    [
      t,
      hasPermission,
      hasPermissionGroup,
      userInfo,
      isAuthenticated,
      isInitialized,
    ]
  )
}
