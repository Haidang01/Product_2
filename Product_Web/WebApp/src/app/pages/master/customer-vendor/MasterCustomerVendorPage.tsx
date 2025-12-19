import { CommonPage } from '@/shared/components/business'
import { SCREEN_CODES } from '@/shared/constants'

const MasterCustomerVendorPage = () => {
  const screenCode = SCREEN_CODES.MASTER.CUSTOMER_VENDOR

  return (
    <CommonPage screenCode={screenCode} />
  )
}

export default MasterCustomerVendorPage
