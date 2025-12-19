/**
 * Screen codes object - Nested by business domain
 * TypeScript IntelliSense friendly with hierarchical structure
 */
export const SCREEN_CODES = {
  // Root & Auth
  AUTH: {
    HOME: 'Home',
    LOGIN: 'Login',
    REGISTER: 'Register',
    DASHBOARD: 'Dashboard',
    TRACEABILITY: 'ProduceTraceability',
  },

  // Master Data Management
  MASTER: {
    ROOT: 'Master',
    ITEM: 'MasterItem',
    PRODUCT_TYPE: 'MasterProductType',
    PRODUCT_GROUP: 'MasterProductGroup',
    ERROR: 'MasterError',
    BOM: 'MasterBom',
    PROCESS: 'MasterProcess',
    MOLD: 'MasterMold',
    FACTORY: 'MasterFactory',
    PRODUCE_TIME: 'MasterProduceTime',
    MACHINE: 'MasterMachine',
    LOCATION: 'MasterLocation',
    WORK_CENTER: 'MasterWorkCenter',
    PURCHASE_PRICE: 'MasterPurchasePrice',
    SALE_PRICE: 'MasterSalePrice',
    PRODUCT_PROCESS: 'MasterProductProcess',
    CUSTOMER_VENDOR: 'MasterCustomerVendor',
  },

  // Sales Management
  SALE: {
    ROOT: 'Sale',
    ORDER: 'SaleOrder',
    ORDER_HISTORY: 'HistorySaleOrder',
  },

  // Purchase Management
  PURCHASE: {
    ROOT: 'Purchase',
    ORDER: 'PurchaseOrder',
    ORDER_HISTORY: 'PurchaseOrderHistory',
  },

  // Production Management
  PRODUCE: {
    ROOT: 'Produce',
    INSTRUCTION: 'ProduceInstruction',
    INSTRUCTION_HISTORY: 'ProduceInstructionHistory',
    INSTRUCTION_PROGRESS: 'ProduceInstructionProgress',
    WITHDRAWAL: 'ProduceWithdrawal',
    WITHDRAWAL_DETAIL: 'ProduceWithdrawalDetail',
    TRANSFER: 'ProduceTransfer',
    TRANSFER_DETAIL: 'ProduceTransferDetail',
  },

  // Print & Label Management
  PRINT: {
    LABEL_HISTORY: 'LabelPrintHistory',
  },

  // Stock & Warehouse Management
  STOCK: {
    ROOT: 'Stock',
    WAREHOUSE_DIAGRAM: 'WarehouseDiagram',
    TRANSFER: 'StockTransfer',
    TRANSFER_DETAIL: 'StockTransferDetail',
    INVENTORY: 'StockInventory',
    REPORT: 'StockReport',
    FIRST: 'StockFirst',
    REPORT_DETAIL: 'StockReportDetail',
    STOCK_IN: 'StockIn',
    STOCK_OUT: 'StockOut',
  },

  // User Management
  USER: {
    ROOT: 'User',
    ACCOUNT: 'UserAccount',
    GROUP: 'UserGroup',
    CONFIG: 'UserConfig',
  },

  // System Administration
  SYSTEM: {
    ROOT: 'System',
    MENU: 'SystemMenu',
    SCREEN: 'SystemScreen',
    DICTIONARY: 'SystemDictionary',
    CONSTANT: 'SystemConstant',
    TRANSLATE: 'SystemTranslate',
  },
} as const
