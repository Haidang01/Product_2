import { CommonPage } from '@/shared/components/business'
import { SCREEN_CODES } from '@/shared/constants'

const MasterPurchasePricePage = () => {
  const screenCode = SCREEN_CODES.MASTER.PURCHASE_PRICE

  return (
    <CommonPage
      screenCode={screenCode}
    />
  )
}

export default MasterPurchasePricePage
