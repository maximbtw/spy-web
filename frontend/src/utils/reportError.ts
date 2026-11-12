import {isAxiosError} from 'axios'
import {useNotificationStore} from '../stores/notificationStore.ts'

const reportedErrors = new WeakSet<object>()

export function reportError(error: unknown, fallback = 'Operation failed. Please try again.'): void {
    if (typeof error === 'object' && error !== null) {
        if (reportedErrors.has(error)) return
        reportedErrors.add(error)
    }

    if (isAxiosError(error)) {
        const status = error.response?.status
        if (status === 401) return

        const data: unknown = error.response?.data
        if (!error.response) {
            fallback = 'Network error. Check your connection.'
        } else if (status && status >= 500) {
            fallback = 'Server error. Please try again later.'
        } else if (typeof data === 'string' && data.trim()) {
            fallback = data
        }
    }

    useNotificationStore().notify(fallback, 'error')
}
