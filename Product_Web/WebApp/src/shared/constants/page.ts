import { SCREEN_CODES } from './screenCodes'

const PAGE_ROUTES = {
  ROOT: { path: '/', screenCode: SCREEN_CODES.AUTH.HOME },

  // AUTH
  LOGIN: { path: '/login', screenCode: SCREEN_CODES.AUTH.LOGIN },
  REGISTER: { path: '/register', screenCode: SCREEN_CODES.AUTH.REGISTER },

  // DASHBOARD
  DASHBOARD: { path: '/dashboard', screenCode: SCREEN_CODES.AUTH.DASHBOARD },
  TRACEABILITY: { path: '/traceability', screenCode: SCREEN_CODES.AUTH.TRACEABILITY },

  // MASTER
  MASTER: {
    ROOT: { path: '/master', screenCode: SCREEN_CODES.MASTER.ROOT },
    PRODUCT: { path: '/master/product', screenCode: SCREEN_CODES.MASTER.ITEM },
    PRODUCT_TYPE: { path: '/master/product-type', screenCode: SCREEN_CODES.MASTER.PRODUCT_TYPE },
    PRODUCT_GROUP: { path: '/master/product-group', screenCode: SCREEN_CODES.MASTER.PRODUCT_GROUP },
    ERROR: { path: '/master/error', screenCode: SCREEN_CODES.MASTER.ERROR },
    BOM: { path: '/master/bom', screenCode: 'MasterBom' },
    PROCESS: { path: '/master/process', screenCode: 'MasterProcess' },
    MOLD: { path: '/master/mold', screenCode: 'MasterMold' },
    FACTORY: { path: '/master/factory', screenCode: 'MasterFactory' },
    PRODUCE_TIME: { path: '/master/produce-time', screenCode: SCREEN_CODES.MASTER.PRODUCE_TIME },
    MACHINE: { path: '/master/machine', screenCode: SCREEN_CODES.MASTER.MACHINE },
    LOCATION: { path: '/master/location', screenCode: SCREEN_CODES.MASTER.LOCATION },
    WORK_CENTER: { path: '/master/work-center', screenCode: SCREEN_CODES.MASTER.WORK_CENTER },
    PURCHASE_PRICE: { path: '/master/purchase-price', screenCode: SCREEN_CODES.MASTER.PURCHASE_PRICE },
    SALE_PRICE: { path: '/master/sale-price', screenCode: SCREEN_CODES.MASTER.SALE_PRICE },
    PRODUCT_PROCESS: { path: '/master/product-process', screenCode: SCREEN_CODES.MASTER.PRODUCT_PROCESS },
    VENDOR_CUSTOMER: { path: '/master/vendor-customer', screenCode: SCREEN_CODES.MASTER.CUSTOMER_VENDOR },
  },

  // SALE
  SALE: {
    ROOT: { path: '/sale', screenCode: SCREEN_CODES.SALE.ROOT },
    SALE_ORDER: { path: '/sale/sale-order', screenCode: SCREEN_CODES.SALE.ORDER },
    HISTORY_SALE_ORDER: { path: '/sale/history-sale-order', screenCode: SCREEN_CODES.SALE.ORDER_HISTORY },
  },

  // PURCHASE
  PURCHASE: {
    ROOT: { path: '/purchase', screenCode: SCREEN_CODES.PURCHASE.ROOT },
    PURCHASE_ORDER: { path: '/purchase/purchase-order', screenCode: SCREEN_CODES.PURCHASE.ORDER },
    ORDER_HISTORY: { path: '/purchase/order-history', screenCode: SCREEN_CODES.PURCHASE.ORDER_HISTORY },
  },

  // PRODUCE
  PRODUCE: {
    ROOT: { path: '/produce', screenCode: SCREEN_CODES.PRODUCE.ROOT },
    PRODUCE_INSTRUCTION: {
      path: '/produce/produce-instruction',
      screenCode: SCREEN_CODES.PRODUCE.INSTRUCTION,
    },
    PRODUCE_INSTRUCTION_HISTORY: {
      path: '/produce/produce-instruction-history',
      screenCode: SCREEN_CODES.PRODUCE.INSTRUCTION_HISTORY,
    },
    PRODUCE_INSTRUCTION_PROGRESS: {
      path: '/produce/produce-instruction-progress',
      screenCode: SCREEN_CODES.PRODUCE.INSTRUCTION_PROGRESS,
    },
    PRODUCE_WITHDRAWAL: {
      path: '/produce/produce-withdrawal',
      screenCode: SCREEN_CODES.PRODUCE.WITHDRAWAL,
    },
    PRODUCE_WITHDRAWAL_DETAIL: {
      path: '/produce/produce-withdrawal-detail',
      screenCode: SCREEN_CODES.PRODUCE.WITHDRAWAL_DETAIL,
    },
    PRODUCE_TRANSFER: {
      path: '/produce/produce-transfer',
      screenCode: SCREEN_CODES.PRODUCE.TRANSFER,
    },
    PRODUCE_TRANSFER_DETAIL: {
      path: '/produce/produce-transfer-detail',
      screenCode: SCREEN_CODES.PRODUCE.TRANSFER_DETAIL,
    },
  },

  // PRINT HISTORY
  PRINT_HISTORY: {
    LABEL_PRINT_HISTORY: {
      path: '/label-print-history',
      screenCode: SCREEN_CODES.PRINT.LABEL_HISTORY,
    },
  },

  // STOCK
  STOCK: {
    ROOT: { path: '/stock', screenCode: SCREEN_CODES.STOCK.ROOT },
    STOCK_IN: {
      path: '/stock/stock-in',
      screenCode: SCREEN_CODES.STOCK.STOCK_IN,
    },
    STOCK_OUT: {
      path: '/stock/stock-out',
      screenCode: SCREEN_CODES.STOCK.STOCK_OUT,
    },
    WAREHOUSE_DIAGRAM: {
      path: '/stock/warehouse-diagram',
      screenCode: SCREEN_CODES.STOCK.WAREHOUSE_DIAGRAM,
    },
    STOCK_TRANSFER: {
      path: '/stock/stock-transfer',
      screenCode: SCREEN_CODES.STOCK.TRANSFER,
    },
    STOCK_TRANSFER_DETAIL: {
      path: '/stock/stock-transfer-detail',
      screenCode: SCREEN_CODES.STOCK.TRANSFER_DETAIL,
    },
    STOCK_INVENTORY: {
      path: '/stock/stock-inventory',
      screenCode: SCREEN_CODES.STOCK.INVENTORY,
    },
    STOCK_REPORT: {
      path: '/stock/stock-report',
      screenCode: SCREEN_CODES.STOCK.REPORT,
    },
    STOCK_REPORT_DETAIL: {
      path: '/stock/stock-report-detail',
      screenCode: SCREEN_CODES.STOCK.REPORT_DETAIL,
    },
    STOCK_FIRST: {
      path: '/stock/stock-first',
      screenCode: SCREEN_CODES.STOCK.FIRST,
    },
  },

  // USER (separate from SYSTEM)
  USER: {
    ROOT: { path: '/user', screenCode: SCREEN_CODES.USER.ROOT },
    ACCOUNT: { path: '/user/account', screenCode: SCREEN_CODES.USER.ACCOUNT },
    GROUP: { path: '/user/group', screenCode: SCREEN_CODES.USER.GROUP },
    CONFIG: { path: '/user/config', screenCode: SCREEN_CODES.USER.CONFIG },
  },

  // SYSTEM
  SYSTEM: {
    ROOT: { path: '/system', screenCode: SCREEN_CODES.SYSTEM.ROOT },
    SYSTEM_MENU: { path: '/system/system-menu', screenCode: SCREEN_CODES.SYSTEM.MENU },
    SYSTEM_SCREEN: { path: '/system/system-screen', screenCode: SCREEN_CODES.SYSTEM.SCREEN },
    SYSTEM_DICTIONARY: { path: '/system/system-dictionary', screenCode: SCREEN_CODES.SYSTEM.DICTIONARY },
    SYSTEM_CONSTANT: { path: '/system/system-constant', screenCode: SCREEN_CODES.SYSTEM.CONSTANT },
    SYSTEM_TRANSLATE: { path: '/system/system-translate', screenCode: SCREEN_CODES.SYSTEM.TRANSLATE },
  },
}

export default PAGE_ROUTES
