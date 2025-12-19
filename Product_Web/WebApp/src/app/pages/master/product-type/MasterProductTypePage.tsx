import { CommonPage } from '@/shared/components/business'
import { SCREEN_CODES } from '@/shared/constants'

const MasterProductTypePage = () => {
  const screenCode = SCREEN_CODES.MASTER.PRODUCT_TYPE

  return (
    <CommonPage
      screenCode={screenCode}
    />
  )
}

export default MasterProductTypePage
