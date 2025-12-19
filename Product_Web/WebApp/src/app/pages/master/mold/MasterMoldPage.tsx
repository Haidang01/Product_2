import { CommonPage } from '@/shared/components/business'
import { SCREEN_CODES } from '@/shared/constants'

const MasterMoldPage = () => {
  const screenCode = SCREEN_CODES.MASTER.MOLD

  return (
    <CommonPage
      screenCode={screenCode}
    />
  )
}

export default MasterMoldPage
