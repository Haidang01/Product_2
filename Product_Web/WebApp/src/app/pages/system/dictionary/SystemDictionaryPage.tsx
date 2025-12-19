import { CommonPage } from '@/shared/components'
import { SCREEN_CODES } from '@/shared/constants'

const SystemDictionaryPage = () => {
  const screenCode = SCREEN_CODES.SYSTEM.DICTIONARY

  return (
    <CommonPage
      screenCode={screenCode}
    />
  )
}

export default SystemDictionaryPage
