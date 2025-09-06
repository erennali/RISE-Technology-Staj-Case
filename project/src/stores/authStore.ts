import { create } from 'zustand'
import { persist } from 'zustand/middleware'
import { User, AuthResponse } from '@/types'
import { authApi } from '@/services/api'

interface AuthState {
  user: User | null
  token: string | null
  refreshTokenValue: string | null
  isAuthenticated: boolean
  isLoading: boolean
  login: (email: string, password: string) => Promise<AuthResponse>
  register: (data: any) => Promise<AuthResponse>
  logout: () => void
  refreshToken: () => Promise<boolean>
  isTokenExpired: () => boolean
  isTokenExpiringSoon: () => boolean
  updateProfile: (data: any) => Promise<void>
}

export const useAuthStore = create<AuthState>()(
  persist(
    (set, get) => ({
      user: null,
      token: null,
      refreshTokenValue: null,
      isAuthenticated: false,
      isLoading: false,

      login: async (email: string, password: string) => {
        set({ isLoading: true })
        try {
          const response = await authApi.login({ email, password })
          if (response.success && response.accessToken && response.user) {
            set({
              user: response.user,
              token: response.accessToken,
              refreshTokenValue: response.refreshToken || null,
              isAuthenticated: true,
              isLoading: false,
            })
          }
          return response
        } catch (error) {
          set({ isLoading: false })
          throw error
        }
      },

      register: async (data) => {
        set({ isLoading: true })
        try {
          const response = await authApi.register(data)
          if (response.success && response.accessToken && response.user) {
            set({
              user: response.user,
              token: response.accessToken,
              refreshTokenValue: response.refreshToken || null,
              isAuthenticated: true,
              isLoading: false,
            })
          }
          return response
        } catch (error) {
          set({ isLoading: false })
          throw error
        }
      },

      logout: () => {
        set({
          user: null,
          token: null,
          refreshTokenValue: null,
          isAuthenticated: false,
          isLoading: false,
        })
      },

      isTokenExpired: () => {
        const { token } = get()
        if (!token) return true

        try {
          // Decode JWT token to check expiration
          const payload = JSON.parse(atob(token.split('.')[1]))
          const currentTime = Date.now() / 1000
          return payload.exp < currentTime
        } catch {
          return true
        }
      },

      isTokenExpiringSoon: () => {
        const { token } = get()
        if (!token) return true

        try {
          // Decode JWT token to check if it expires within 5 minutes
          const payload = JSON.parse(atob(token.split('.')[1]))
          const currentTime = Date.now() / 1000
          const fiveMinutesFromNow = currentTime + (5 * 60) // 5 minutes in seconds
          return payload.exp < fiveMinutesFromNow
        } catch {
          return true
        }
      },

      refreshToken: async () => {
        try {
          const { refreshTokenValue } = get()
          if (!refreshTokenValue) {
            return false
          }
          const response = await authApi.refreshToken(refreshTokenValue)
          if (response.success && response.accessToken && response.user) {
            set({
              token: response.accessToken,
              refreshTokenValue: response.refreshToken || refreshTokenValue,
              user: response.user,
              isAuthenticated: true,
            })
            return true
          }
          return false
        } catch (error: any) {
          console.error('Token refresh failed:', error)
          // If refresh fails due to backend not supporting it, just return false
          // Don't logout here as the user might still be authenticated
          return false
        }
      },

      updateProfile: async (data) => {
        const { user } = get()
        if (user) {
          const updatedUser = { ...user, ...data }
          set({ user: updatedUser })
        }
      },
    }),
    {
      name: 'auth-storage',
      partialize: (state) => ({
        user: state.user,
        token: state.token,
        isAuthenticated: state.isAuthenticated,
      }),
    }
  )
)