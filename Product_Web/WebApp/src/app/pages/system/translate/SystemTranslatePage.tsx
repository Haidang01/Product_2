import { CommonPage } from '@/shared/components/business'
import { SCREEN_CODES } from '@/shared/constants'

const SystemTranslatePage = () => {
  const screenCode = SCREEN_CODES.SYSTEM.TRANSLATE

  return (
    <CommonPage
      screenCode={screenCode}
    />
  )
}

export default SystemTranslatePage
