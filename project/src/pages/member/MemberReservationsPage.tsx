import { useQuery } from '@tanstack/react-query'
import { memberApi } from '@/services/api'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/Card'
import LoadingSpinner from '@/components/ui/LoadingSpinner'
import {
    CalendarIcon,
    ClockIcon,
    CheckCircleIcon,
    XCircleIcon,
    QueueListIcon,
} from '@heroicons/react/24/outline'
import { useState } from 'react'

export default function MemberReservationsPage() {
    const [activeTab, setActiveTab] = useState<'active' | 'completed' | 'cancelled'>('active')

    const { data: reservationHistory, isLoading } = useQuery({
        queryKey: ['member-reservations'],
        queryFn: () => memberApi.getReservationHistory(),
    })

    if (isLoading) {
        return (
            <div className="flex items-center justify-center h-64">
                <LoadingSpinner size="lg" />
            </div>
        )
    }

    const activeReservations = reservationHistory?.activeReservations || []
    const completedReservations = reservationHistory?.completedReservations || []
    const cancelledReservations = reservationHistory?.cancelledReservations || []

    const tabs = [
        { id: 'active', name: 'Active Reservations', count: activeReservations.length },
        { id: 'completed', name: 'Completed', count: completedReservations.length },
        { id: 'cancelled', name: 'Cancelled', count: cancelledReservations.length },
    ]

    return (
        <div className="space-y-6">
            <div>
                <h1 className="text-2xl font-bold text-gray-900">My Reservations</h1>
                <p className="mt-1 text-sm text-gray-500">
                    Track your book reservations and waiting queues.
                </p>
            </div>

            {/* Tabs */}
            <div className="border-b border-gray-200">
                <nav className="-mb-px flex space-x-8">
                    {tabs.map((tab) => (
                        <button
                            key={tab.id}
                            onClick={() => setActiveTab(tab.id as 'active' | 'completed' | 'cancelled')}
                            className={`whitespace-nowrap py-2 px-1 border-b-2 font-medium text-sm ${activeTab === tab.id
                                    ? 'border-blue-500 text-blue-600'
                                    : 'border-transparent text-gray-500 hover:text-gray-700 hover:border-gray-300'
                                }`}
                        >
                            {tab.name}
                            <span className={`ml-2 py-0.5 px-2 rounded-full text-xs ${activeTab === tab.id
                                    ? 'bg-blue-100 text-blue-600'
                                    : 'bg-gray-100 text-gray-600'
                                }`}>
                                {tab.count}
                            </span>
                        </button>
                    ))}
                </nav>
            </div>

            {/* Active Reservations Tab */}
            {activeTab === 'active' && (
                <div className="space-y-6">
                    {activeReservations.length > 0 ? (
                        <>
                            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
                                {/* Summary Cards */}
                                <Card>
                                    <CardContent className="p-6">
                                        <div className="flex items-center">
                                            <div className="p-3 rounded-lg bg-blue-100">
                                                <CalendarIcon className="h-6 w-6 text-blue-600" />
                                            </div>
                                            <div className="ml-4">
                                                <p className="text-sm font-medium text-gray-600">Active Reservations</p>
                                                <p className="text-2xl font-bold text-gray-900">{activeReservations.length}</p>
                                            </div>
                                        </div>
                                    </CardContent>
                                </Card>

                                <Card>
                                    <CardContent className="p-6">
                                        <div className="flex items-center">
                                            <div className="p-3 rounded-lg bg-green-100">
                                                <QueueListIcon className="h-6 w-6 text-green-600" />
                                            </div>
                                            <div className="ml-4">
                                                <p className="text-sm font-medium text-gray-600">Avg. Queue Position</p>
                                                <p className="text-2xl font-bold text-gray-900">
                                                    {activeReservations.length > 0
                                                        ? Math.round(activeReservations.reduce((sum, r) => sum + r.queuePosition, 0) / activeReservations.length)
                                                        : 0}
                                                </p>
                                            </div>
                                        </div>
                                    </CardContent>
                                </Card>

                                <Card>
                                    <CardContent className="p-6">
                                        <div className="flex items-center">
                                            <div className="p-3 rounded-lg bg-yellow-100">
                                                <ClockIcon className="h-6 w-6 text-yellow-600" />
                                            </div>
                                            <div className="ml-4">
                                                <p className="text-sm font-medium text-gray-600">Expiring Soon</p>
                                                <p className="text-2xl font-bold text-gray-900">
                                                    {activeReservations.filter(r =>
                                                        (new Date(r.expiryDate).getTime() - new Date().getTime()) / (1000 * 60 * 60 * 24) <= 7
                                                    ).length}
                                                </p>
                                            </div>
                                        </div>
                                    </CardContent>
                                </Card>
                            </div>

                            {/* Active Reservations List */}
                            <Card>
                                <CardHeader>
                                    <CardTitle>Active Reservations</CardTitle>
                                </CardHeader>
                                <CardContent>
                                    <div className="space-y-4">
                                        {activeReservations.map((reservation) => (
                                            <div key={reservation.reservationId} className="flex items-center justify-between p-4 border rounded-lg">
                                                <div className="flex-1">
                                                    <h4 className="font-medium text-gray-900">{reservation.bookTitle}</h4>
                                                    <p className="text-sm text-gray-600">by {reservation.bookAuthor}</p>
                                                    <p className="text-xs text-gray-500">
                                                        Reservation: {reservation.reservationNumber}
                                                    </p>
                                                    <div className="flex items-center space-x-4 mt-2">
                                                        <div className="flex items-center text-xs text-gray-500">
                                                            <CalendarIcon className="h-4 w-4 mr-1" />
                                                            Reserved: {new Date(reservation.reservationDate).toLocaleDateString()}
                                                        </div>
                                                        <div className="flex items-center text-xs text-gray-500">
                                                            <ClockIcon className="h-4 w-4 mr-1" />
                                                            Expires: {new Date(reservation.expiryDate).toLocaleDateString()}
                                                        </div>
                                                    </div>
                                                </div>
                                                <div className="flex items-center space-x-4">
                                                    <div className="text-center">
                                                        <div className="inline-flex items-center px-3 py-1 rounded-full text-sm font-medium bg-blue-100 text-blue-800">
                                                            <QueueListIcon className="h-4 w-4 mr-1" />
                                                            Position {reservation.queuePosition}
                                                        </div>
                                                        <p className="text-xs text-gray-500 mt-1">
                                                            {reservation.queuePosition === 1
                                                                ? 'Next in line!'
                                                                : `${reservation.queuePosition - 1} people ahead`}
                                                        </p>
                                                    </div>
                                                    <div className="text-right">
                                                        <span className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium ${reservation.status === 'Active'
                                                                ? 'bg-green-100 text-green-800'
                                                                : 'bg-yellow-100 text-yellow-800'
                                                            }`}>
                                                            {reservation.status}
                                                        </span>
                                                    </div>
                                                </div>
                                            </div>
                                        ))}
                                    </div>
                                </CardContent>
                            </Card>
                        </>
                    ) : (
                        <Card>
                            <CardContent className="p-12 text-center">
                                <CalendarIcon className="h-12 w-12 text-gray-400 mx-auto mb-4" />
                                <h3 className="text-lg font-medium text-gray-900 mb-2">No Active Reservations</h3>
                                <p className="text-gray-500 mb-6">
                                    You don't have any active reservations. Reserve books that are currently unavailable!
                                </p>
                                <button className="inline-flex items-center px-4 py-2 border border-transparent text-sm font-medium rounded-md text-white bg-blue-600 hover:bg-blue-700">
                                    Browse Books
                                </button>
                            </CardContent>
                        </Card>
                    )}
                </div>
            )}

            {/* Completed Reservations Tab */}
            {activeTab === 'completed' && (
                <div className="space-y-6">
                    {completedReservations.length > 0 ? (
                        <Card>
                            <CardHeader>
                                <CardTitle>Completed Reservations</CardTitle>
                            </CardHeader>
                            <CardContent>
                                <div className="space-y-4">
                                    {completedReservations.map((reservation) => (
                                        <div key={reservation.reservationId} className="flex items-center justify-between p-4 border rounded-lg bg-green-50">
                                            <div className="flex-1">
                                                <h4 className="font-medium text-gray-900">{reservation.bookTitle}</h4>
                                                <p className="text-sm text-gray-600">by {reservation.bookAuthor}</p>
                                                <p className="text-xs text-gray-500">
                                                    Reservation: {reservation.reservationNumber}
                                                </p>
                                                <div className="flex items-center space-x-4 mt-2">
                                                    <div className="flex items-center text-xs text-gray-500">
                                                        <CalendarIcon className="h-4 w-4 mr-1" />
                                                        Reserved: {new Date(reservation.reservationDate).toLocaleDateString()}
                                                    </div>
                                                    {reservation.fulfilledDate && (
                                                        <div className="flex items-center text-xs text-gray-500">
                                                            <CheckCircleIcon className="h-4 w-4 mr-1" />
                                                            Fulfilled: {new Date(reservation.fulfilledDate).toLocaleDateString()}
                                                        </div>
                                                    )}
                                                    <div className="flex items-center text-xs text-gray-500">
                                                        <ClockIcon className="h-4 w-4 mr-1" />
                                                        Expired: {new Date(reservation.expiryDate).toLocaleDateString()}
                                                    </div>
                                                </div>
                                            </div>
                                            <div className="flex items-center space-x-4">
                                                <div className="text-center">
                                                    <div className="inline-flex items-center px-3 py-1 rounded-full text-sm font-medium bg-green-100 text-green-800">
                                                        <CheckCircleIcon className="h-4 w-4 mr-1" />
                                                        Completed
                                                    </div>
                                                    <p className="text-xs text-gray-500 mt-1">
                                                        Position was {reservation.queuePosition}
                                                    </p>
                                                </div>
                                            </div>
                                        </div>
                                    ))}
                                </div>

                                {/* Pagination Info */}
                                {reservationHistory?.pagination && (
                                    <div className="flex items-center justify-between mt-6 pt-6 border-t">
                                        <div className="text-sm text-gray-500">
                                            Showing {completedReservations.length} of {reservationHistory.pagination.totalItems} entries
                                        </div>
                                        <div className="flex items-center space-x-2">
                                            <button
                                                disabled={!reservationHistory.pagination.hasPreviousPage}
                                                className="px-3 py-1 text-sm border rounded-md disabled:opacity-50 disabled:cursor-not-allowed hover:bg-gray-50"
                                            >
                                                Previous
                                            </button>
                                            <span className="px-3 py-1 text-sm">
                                                Page {reservationHistory.pagination.currentPage} of {reservationHistory.pagination.totalPages}
                                            </span>
                                            <button
                                                disabled={!reservationHistory.pagination.hasNextPage}
                                                className="px-3 py-1 text-sm border rounded-md disabled:opacity-50 disabled:cursor-not-allowed hover:bg-gray-50"
                                            >
                                                Next
                                            </button>
                                        </div>
                                    </div>
                                )}
                            </CardContent>
                        </Card>
                    ) : (
                        <Card>
                            <CardContent className="p-12 text-center">
                                <CheckCircleIcon className="h-12 w-12 text-gray-400 mx-auto mb-4" />
                                <h3 className="text-lg font-medium text-gray-900 mb-2">No Completed Reservations</h3>
                                <p className="text-gray-500">
                                    You haven't completed any reservations yet.
                                </p>
                            </CardContent>
                        </Card>
                    )}
                </div>
            )}

            {/* Cancelled Reservations Tab */}
            {activeTab === 'cancelled' && (
                <div className="space-y-6">
                    {cancelledReservations.length > 0 ? (
                        <Card>
                            <CardHeader>
                                <CardTitle>Cancelled Reservations</CardTitle>
                            </CardHeader>
                            <CardContent>
                                <div className="space-y-4">
                                    {cancelledReservations.map((reservation) => (
                                        <div key={reservation.reservationId} className="flex items-center justify-between p-4 border rounded-lg bg-red-50">
                                            <div className="flex-1">
                                                <h4 className="font-medium text-gray-900">{reservation.bookTitle}</h4>
                                                <p className="text-sm text-gray-600">by {reservation.bookAuthor}</p>
                                                <p className="text-xs text-gray-500">
                                                    Reservation: {reservation.reservationNumber}
                                                </p>
                                                <div className="flex items-center space-x-4 mt-2">
                                                    <div className="flex items-center text-xs text-gray-500">
                                                        <CalendarIcon className="h-4 w-4 mr-1" />
                                                        Reserved: {new Date(reservation.reservationDate).toLocaleDateString()}
                                                    </div>
                                                    <div className="flex items-center text-xs text-gray-500">
                                                        <ClockIcon className="h-4 w-4 mr-1" />
                                                        Expired: {new Date(reservation.expiryDate).toLocaleDateString()}
                                                    </div>
                                                </div>
                                            </div>
                                            <div className="flex items-center space-x-4">
                                                <div className="text-center">
                                                    <div className="inline-flex items-center px-3 py-1 rounded-full text-sm font-medium bg-red-100 text-red-800">
                                                        <XCircleIcon className="h-4 w-4 mr-1" />
                                                        Cancelled
                                                    </div>
                                                    <p className="text-xs text-gray-500 mt-1">
                                                        Position was {reservation.queuePosition}
                                                    </p>
                                                </div>
                                            </div>
                                        </div>
                                    ))}
                                </div>

                                {/* Pagination Info */}
                                {reservationHistory?.pagination && (
                                    <div className="flex items-center justify-between mt-6 pt-6 border-t">
                                        <div className="text-sm text-gray-500">
                                            Showing {cancelledReservations.length} of {reservationHistory.pagination.totalItems} entries
                                        </div>
                                        <div className="flex items-center space-x-2">
                                            <button
                                                disabled={!reservationHistory.pagination.hasPreviousPage}
                                                className="px-3 py-1 text-sm border rounded-md disabled:opacity-50 disabled:cursor-not-allowed hover:bg-gray-50"
                                            >
                                                Previous
                                            </button>
                                            <span className="px-3 py-1 text-sm">
                                                Page {reservationHistory.pagination.currentPage} of {reservationHistory.pagination.totalPages}
                                            </span>
                                            <button
                                                disabled={!reservationHistory.pagination.hasNextPage}
                                                className="px-3 py-1 text-sm border rounded-md disabled:opacity-50 disabled:cursor-not-allowed hover:bg-gray-50"
                                            >
                                                Next
                                            </button>
                                        </div>
                                    </div>
                                )}
                            </CardContent>
                        </Card>
                    ) : (
                        <Card>
                            <CardContent className="p-12 text-center">
                                <XCircleIcon className="h-12 w-12 text-gray-400 mx-auto mb-4" />
                                <h3 className="text-lg font-medium text-gray-900 mb-2">No Cancelled Reservations</h3>
                                <p className="text-gray-500">
                                    You haven't cancelled any reservations.
                                </p>
                            </CardContent>
                        </Card>
                    )}
                </div>
            )}
        </div>
    )
}


