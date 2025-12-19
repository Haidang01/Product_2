import { SCREEN_CODES } from '@/shared/constants'
import { CommonPage } from '@/shared/components/business'

const MasterProductProcessPage = () => {
  const screenCode = SCREEN_CODES.MASTER.PRODUCT_PROCESS

  return (
    <CommonPage
      pageTitle='screens.master.product_process'
      screenCode={screenCode}
    />
  )
}
export default MasterProductProcessPage
