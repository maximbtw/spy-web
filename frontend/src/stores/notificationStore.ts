import { defineStore } from 'pinia'
import { ref } from 'vue'

export type NotificationType = 'error' | 'warning' | 'info' | 'success'

interface Notification {
    id: number
    message: string
    type: NotificationType
}

export const useNotificationStore = defineStore('notification', () => {
    const notifications = ref<Notification[]>([])
    let nextId = 0

    function notify(message: string, type: NotificationType = 'error', timeout: number = 5000) {
        const id = nextId++
        notifications.value.push({ id, message, type })

        setTimeout(() => {
            removeNotification(id)
        }, timeout)
    }

    function removeNotification(id: number) {
        notifications.value = notifications.value.filter(n => n.id !== id)
    }

    return { notifications, notify, removeNotification }
})