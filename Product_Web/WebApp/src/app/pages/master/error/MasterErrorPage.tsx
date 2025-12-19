import { CommonPage } from '@/shared/components/business'
import { SCREEN_CODES } from '@/shared/constants'

const MasterErrorPage = () => {
  const screenCode = SCREEN_CODES.MASTER.ERROR

  return (
    <CommonPage pageTitle='screens.master.error' screenCode={screenCode} />
  )
}

export default MasterErrorPage
