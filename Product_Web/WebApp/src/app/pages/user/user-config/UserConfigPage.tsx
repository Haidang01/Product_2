import { CommonPage } from '@/shared/components'
import { SCREEN_CODES } from '@/shared/constants'

const UserConfigPage = () => {
  const screenCode = SCREEN_CODES.USER.CONFIG

  return (
    <CommonPage
      screenCode={screenCode}
      features={{
        add: false,
        delete: false,
        uploadFile: false,
        downloadTemplate: false
      }}
    />
  )
}

export default UserConfigPage
