import { CommonPage } from '@/shared/components/business'
import { SCREEN_CODES } from '@/shared/constants'

const MasterFactoryPage = () => {
  const screenCode = SCREEN_CODES.MASTER.FACTORY

  return (
    <CommonPage
      screenCode={screenCode}
    />
  )
}

export default MasterFactoryPage
