import { CommonPage } from '@/shared/components/business'
import { SCREEN_CODES } from '@/shared/constants/screenCodes'

const SystemMenuPage = () => {
  const screenCode = SCREEN_CODES.SYSTEM.MENU

  return (
    <CommonPage
      screenCode={screenCode}
    />
  )
}

export default SystemMenuPage
