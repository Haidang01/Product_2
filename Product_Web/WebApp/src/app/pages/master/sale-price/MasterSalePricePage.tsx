import { CommonPage } from '@/shared/components/business'
import { SCREEN_CODES } from '@/shared/constants/screenCodes'

const MasterSalePricePage = () => {
  const screenCode = SCREEN_CODES.MASTER.SALE_PRICE

  return (
    <CommonPage
      screenCode={screenCode}
    />
  )
}

export default MasterSalePricePage
