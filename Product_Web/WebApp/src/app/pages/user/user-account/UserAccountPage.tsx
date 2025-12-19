import { CommonPage } from '@/shared/components'
import { SCREEN_CODES } from '@/shared/constants'

const UserAccountPage = () => {
  const screenCode = SCREEN_CODES.USER.ACCOUNT

  return (
    <CommonPage
      screenCode={screenCode}
    />
  )
}

export default UserAccountPage
