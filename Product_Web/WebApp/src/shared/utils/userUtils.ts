// Utility functions for user info access
export const getUserInfo = () => {
  try {
    // Try to get from auth-store first (zustand persist)
    const authData = localStorage.getItem('auth-store');
    if (authData) {
      const parsed = JSON.parse(authData);
      return parsed?.state?.userInfo;
    }

    // Fallback to direct userInfo key
    const userInfoStr = localStorage.getItem('userInfo');
    return userInfoStr ? JSON.parse(userInfoStr) : null;
  } catch {
    return null;
  }
};

export const isAdmin = () => {
  const userInfo = getUserInfo();
  return (userInfo?.groupCode as string)?.toLowerCase() === 'admin';
};
