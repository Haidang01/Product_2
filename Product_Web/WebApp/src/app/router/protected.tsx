import { RouteObject } from 'react-router-dom'

import AuthGuard from '@/middleware/AuthGuard'
import { DashboardLayout } from '@/shared/components/layout'
import { Loadable } from '@/shared/components/ui'
import { lazyModule } from '@/shared/utils/lazy-import'
import PAGE_ROUTES from '@/shared/constants/page'

// 🚀 Helper để tạo Loadable component gọn gàng
const createLoadable = (
  importFn: () => Promise<{ default: React.ComponentType<any> }>
) => Loadable(lazyModule(importFn))

// ⭐ Dashboard - Preload vì quan trọng
const DashboardPage = createLoadable(
  () =>
    import(
      /* webpackChunkName: "dashboard" */ '@/app/pages/dashboard/DashboardPage'
    )
)

// 📁 Master Pages - Group theo feature
const Master = {
  Bom: createLoadable(
    () =>
      import(
        /* webpackChunkName: "master-bom" */ '@/app/pages/master/bom/MasterBomPage'
      )
  ),
  Error: createLoadable(
    () =>
      import(
        /* webpackChunkName: "master-error" */ '@/app/pages/master/error/MasterErrorPage'
      )
  ),
  ProductType: createLoadable(
    () =>
      import(
        /* webpackChunkName: "master-product-type" */ '@/app/pages/master/product-type/MasterProductTypePage'
      )
  ),
  ProductGroup: createLoadable(
    () =>
      import(
        /* webpackChunkName: "master-product-group" */ '@/app/pages/master/product-group/MasterProductGroupPage'
      )
  ),
  ProductProcess: createLoadable(
    () =>
      import(
        /* webpackChunkName: "master-product-process" */ '@/app/pages/master/product-process/MasterProductProcessPage'
      )
  ),
  Factory: createLoadable(
    () =>
      import(
        /* webpackChunkName: "master-factory" */ '@/app/pages/master/factory/MasterFactoryPage'
      )
  ),
  PurchasePrice: createLoadable(
    () =>
      import(
        /* webpackChunkName: "master-purchase-price" */ '@/app/pages/master/purchase-price/MasterPurchasePricePage'
      )
  ),
  SalePrice: createLoadable(
    () =>
      import(
        /* webpackChunkName: "master-sale-price" */ '@/app/pages/master/sale-price/MasterSalePricePage'
      )
  ),
  CustomerVendor: createLoadable(
    () =>
      import(
        /* webpackChunkName: "master-customer-vendor" */ '@/app/pages/master/customer-vendor/MasterCustomerVendorPage'
      )
  ),
  Mold: createLoadable(
    () =>
      import(
        /* webpackChunkName: "master-mold" */ '@/app/pages/master/mold/MasterMoldPage'
      )
  ),
  Product: createLoadable(
    () =>
      import(
        /* webpackChunkName: "master-product" */ '@/app/pages/master/product/MasterProductPage'
      )
  ),
}
const Produce = {
  ProduceInstructionProgress: createLoadable(
    () =>
      import(
        /* webpackChunkName: "master-product" */ '@/app/pages/produce/produce-instruction-progress/ProduceInstructionProgressPage'
      )
  ),
}
// 🔧 System Pages
const System = {
  Screen: createLoadable(
    () =>
      import(
        /* webpackChunkName: "system-screen" */ '@/app/pages/system/screen/SystemScreenPage'
      )
  ),
  Menu: createLoadable(
    () =>
      import(
        /* webpackChunkName: "system-menu" */ '@/app/pages/system/menu/SystemMenuPage'
      )
  ),
  Dictionary: createLoadable(
    () =>
      import(
        /* webpackChunkName: "system-dictionary" */ '@/app/pages/system/dictionary/SystemDictionaryPage'
      )
  ),
  Constant: createLoadable(
    () =>
      import(
        /* webpackChunkName: "system-constant" */ '@/app/pages/system/constant/SystemConstantPage'
      )
  ),
  Translate: createLoadable(
    () =>
      import(
        /* webpackChunkName: "system-translate" */ '@/app/pages/system/translate/SystemTranslatePage'
      )
  ),
}

// 👥 User Pages
const User = {
  Config: createLoadable(
    () =>
      import(
        /* webpackChunkName: "user-config" */ '@/app/pages/user/user-config/UserConfigPage'
      )
  ),
  Account: createLoadable(
    () =>
      import(
        /* webpackChunkName: "user-account" */ '@/app/pages/user/user-account/UserAccountPage'
      )
  ),
  Group: createLoadable(
    () =>
      import(
        /* webpackChunkName: "user-group" */ '@/app/pages/user/user-group/UserGroupPage'
      )
  ),
}

const Sale = {
  Order: createLoadable(
    () =>
      import(
        /* webpackChunkName: "sale-order" */ '@/app/pages/sale/sale-order/SaleOrderPage'
      )
  ),
  OrderHistory: createLoadable(
    () =>
      import(
        /* webpackChunkName: "sale-order-history" */ '@/app/pages/sale/history-sale-order/HistorySaleOrderPage'
      )
  ),
}

const Purchase = {
  Order: createLoadable(
    () =>
      import(
        /* webpackChunkName: "purchase-order" */ '@/app/pages/purchase/purchase-order/PurchaseOrderPage'
      )
  ),
  OrderHistory: createLoadable(
    () =>
      import(
        /* webpackChunkName: "purchase-order-history" */ '@/app/pages/purchase/purchase-order-history/PurchaseOrderHistoryPage'
      )
  ),
}

const Stock = {
  First: createLoadable(
    () =>
      import(
        /* webpackChunkName: "stock-first" */ '@/app/pages/stock/stock-first/StockFirstPage'
      )
  ),
  StockIn: createLoadable(
    () =>
      import(
        /* webpackChunkName: "stock-in" */ '@/app/pages/stock/stock-in/StockInPage'
      )
  ),
  StockOut: createLoadable(
    () =>
      import(
        /* webpackChunkName: "stock-out" */ '@/app/pages/stock/stock-out/StockOutPage'
      )
  ),
  WarehouseDiagram: createLoadable(
    () =>
      import(
        /* webpackChunkName: "warehouse-diagram" */ '@/app/pages/stock/warehouse-diagram/WarehoueDiagram'
      )
  ),
}

/**
 * Protected routes configuration
 * These routes require authentication to access
 * Uses AuthGuard middleware to verify user authentication
 */
const protectedRoutes: RouteObject = {
  id: 'protected',
  Component: AuthGuard,
  children: [
    {
      path: '/',
      Component: DashboardLayout,
      children: [
        // Default dashboard route
        {
          index: true,
          element: <DashboardPage />,
        },
        {
          path: PAGE_ROUTES.DASHBOARD.path,
          element: <DashboardPage />,
        },
        // Sale Routes
        {
          path: PAGE_ROUTES.SALE.ROOT.path,
          children: [
            {
              path: PAGE_ROUTES.SALE.SALE_ORDER.path,
              element: <Sale.Order />,
            },
            {
              path: PAGE_ROUTES.SALE.HISTORY_SALE_ORDER.path,
              element: <Sale.OrderHistory />,
            },
          ],
        },
        // Master Routes
        {
          path: PAGE_ROUTES.MASTER.ROOT.path,
          children: [
            {
              path: PAGE_ROUTES.MASTER.BOM.path,
              element: <Master.Bom />,
            },
            {
              path: PAGE_ROUTES.MASTER.ERROR.path,
              element: <Master.Error />,
            },
            {
              path: PAGE_ROUTES.MASTER.MOLD.path,
              element: <Master.Mold />,
            },
            {
              path: PAGE_ROUTES.MASTER.PRODUCT.path,
              element: <Master.Product />,
            },
            {
              path: PAGE_ROUTES.MASTER.PRODUCT_TYPE.path,
              element: <Master.ProductType />,
            },
            {
              path: PAGE_ROUTES.MASTER.PRODUCT_GROUP.path,
              element: <Master.ProductGroup />,
            },
            {
              path: PAGE_ROUTES.MASTER.PRODUCT_PROCESS.path,
              element: <Master.ProductProcess />,
            },
            {
              path: PAGE_ROUTES.MASTER.VENDOR_CUSTOMER.path,
              element: <Master.CustomerVendor />,
            },
            {
              path: PAGE_ROUTES.MASTER.FACTORY.path,
              element: <Master.Factory />,
            },
            {
              path: PAGE_ROUTES.MASTER.PURCHASE_PRICE.path,
              element: <Master.PurchasePrice />,
            },
            {
              path: PAGE_ROUTES.MASTER.SALE_PRICE.path,
              element: <Master.SalePrice />,
            },
          ],
        },
        {
          path: PAGE_ROUTES.PRODUCE.ROOT.path,
          children: [
            {
              path: PAGE_ROUTES.PRODUCE.PRODUCE_INSTRUCTION_PROGRESS.path,
              element: <Produce.ProduceInstructionProgress />,
            },
          ],
        },
        // Purchase Routes
        {
          path: PAGE_ROUTES.PURCHASE.ROOT.path,
          children: [
            {
              path: PAGE_ROUTES.PURCHASE.PURCHASE_ORDER.path,
              element: <Purchase.Order />,
            },
            {
              path: PAGE_ROUTES.PURCHASE.ORDER_HISTORY.path,
              element: <Purchase.OrderHistory />,
            },
          ],
        },
        // System Routes
        {
          path: PAGE_ROUTES.SYSTEM.ROOT.path,
          children: [
            {
              path: PAGE_ROUTES.SYSTEM.SYSTEM_SCREEN.path,
              element: <System.Screen />,
            },
            {
              path: PAGE_ROUTES.SYSTEM.SYSTEM_MENU.path,
              element: <System.Menu />,
            },
            {
              path: PAGE_ROUTES.SYSTEM.SYSTEM_DICTIONARY.path,
              element: <System.Dictionary />,
            },
            {
              path: PAGE_ROUTES.SYSTEM.SYSTEM_CONSTANT.path,
              element: <System.Constant />,
            },
            {
              path: PAGE_ROUTES.SYSTEM.SYSTEM_TRANSLATE.path,
              element: <System.Translate />,
            },
          ],
        },
        // User Routes
        {
          path: PAGE_ROUTES.USER.ROOT.path,
          children: [
            {
              path: PAGE_ROUTES.USER.ACCOUNT.path,
              element: <User.Account />,
            },
            {
              path: PAGE_ROUTES.USER.CONFIG.path,
              element: <User.Config />,
            },
            {
              path: PAGE_ROUTES.USER.GROUP.path,
              element: <User.Group />,
            },
          ],
        },
        // Stock Routes
        {
          path: PAGE_ROUTES.STOCK.ROOT.path,
          children: [
            {
              path: PAGE_ROUTES.STOCK.STOCK_FIRST.path,
              element: <Stock.First />,
            },
            {
              path: PAGE_ROUTES.STOCK.STOCK_IN.path,
              element: <Stock.StockIn />,
            },
            {
              path: PAGE_ROUTES.STOCK.STOCK_OUT.path,
              element: <Stock.StockOut />,
            },
            {
              path: PAGE_ROUTES.STOCK.WAREHOUSE_DIAGRAM.path,
              element: <Stock.WarehouseDiagram />,
            },
          ],
        },
      ],
    },
  ],
}

export { protectedRoutes }
