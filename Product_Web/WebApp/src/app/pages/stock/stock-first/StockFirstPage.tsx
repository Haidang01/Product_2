import PAGE_ROUTES from '@/shared/constants/page'
import { CommonPage } from '@/shared/components/business'

const StockFirstPage = () => {
  const screenCode = PAGE_ROUTES.STOCK.STOCK_FIRST.screenCode

  return (
    <CommonPage
      screenCode={screenCode}
    />
  )
}

export default StockFirstPage
