import { CommonPage } from '@/shared/components'
import { SCREEN_CODES } from '@/shared/constants'

const SystemConstantPage = () => {
  const screenCode = SCREEN_CODES.SYSTEM.CONSTANT

  return (
    <CommonPage
      screenCode={screenCode}
    />
  )
}

export default SystemConstantPage
