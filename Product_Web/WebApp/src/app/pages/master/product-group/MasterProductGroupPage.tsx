import { SCREEN_CODES } from '@/shared/constants'
import { CommonPage } from '@/shared/components/business'

const MasterProductGroupPage = () => {
  const screenCode = SCREEN_CODES.MASTER.PRODUCT_GROUP

  return (
    <CommonPage
      pageTitle='screens.master.product_group'
      screenCode={screenCode}
    />
  )
}

export default MasterProductGroupPage
