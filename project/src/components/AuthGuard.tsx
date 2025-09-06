import { useEffect, useState } from 'react'
import { useAuthStore } from '@/stores/authStore'
import toast from 'react-hot-toast'

export const AuthGuard = () => {
    const { isAuthenticated, isTokenExpiringSoon, logout } = useAuthStore()
    const [hasShownWarning, setHasShownWarning] = useState(false)

    useEffect(() => {
        if (!isAuthenticated) return

        const checkTokenExpiration = () => {
            if (isTokenExpiringSoon() && !hasShownWarning) {
                toast('Your session will expire soon. Please save your work.', {
                    duration: 5000,
                    icon: '⚠️',
                })
                setHasShownWarning(true)
            }
        }

        // Check immediately
        checkTokenExpiration()

        // Check every minute
        const interval = setInterval(checkTokenExpiration, 60000)

        return () => clearInterval(interval)
    }, [isAuthenticated, isTokenExpiringSoon, hasShownWarning])

    // Reset warning flag when user logs in again
    useEffect(() => {
        if (isAuthenticated) {
            setHasShownWarning(false)
        }
    }, [isAuthenticated])

    return null // This component doesn't render anything
}

