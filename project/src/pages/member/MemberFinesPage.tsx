import { useQuery } from '@tanstack/react-query'
import { memberApi } from '@/services/api'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/Card'
import LoadingSpinner from '@/components/ui/LoadingSpinner'
import {
    CurrencyDollarIcon,
    ExclamationTriangleIcon,
    CheckCircleIcon,
    XCircleIcon,
    ClockIcon,
    CreditCardIcon,
} from '@heroicons/react/24/outline'
import { useState } from 'react'

export default function MemberFinesPage() {
    const [activeTab, setActiveTab] = useState<'pending' | 'paid' | 'waived'>('pending')

    const { data: fineHistory, isLoading } = useQuery({
        queryKey: ['member-fines'],
        queryFn: () => memberApi.getFineHistory(),
    })

    if (isLoading) {
        return (
            <div className="flex items-center justify-center h-64">
                <LoadingSpinner size="lg" />
            </div>
        )
    }

    const pendingFines = fineHistory?.pendingFines || []
    const paidFines = fineHistory?.paidFines || []
    const waivedFines = fineHistory?.waivedFines || []

    const totalPendingAmount = fineHistory?.totalPendingAmount || 0
    const totalPaidAmount = fineHistory?.totalPaidAmount || 0

    const tabs = [
        { id: 'pending', name: 'Pending Fines', count: pendingFines.length, amount: totalPendingAmount },
        { id: 'paid', name: 'Paid Fines', count: paidFines.length, amount: totalPaidAmount },
        { id: 'waived', name: 'Waived Fines', count: waivedFines.length },
    ]

    return (
        <div className="space-y-6">
            <div>
                <h1 className="text-2xl font-bold text-gray-900">My Fines</h1>
                <p className="mt-1 text-sm text-gray-500">
                    Track your library fines and payment history.
                </p>
            </div>

            {/* Summary Cards */}
            <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
                <Card>
                    <CardContent className="p-6">
                        <div className="flex items-center">
                            <div className="p-3 rounded-lg bg-red-100">
                                <ExclamationTriangleIcon className="h-6 w-6 text-red-600" />
                            </div>
                            <div className="ml-4">
                                <p className="text-sm font-medium text-gray-600">Pending Fines</p>
                                <p className="text-2xl font-bold text-gray-900">${totalPendingAmount.toFixed(2)}</p>
                                <p className="text-xs text-gray-500">{pendingFines.length} items</p>
                            </div>
                        </div>
                    </CardContent>
                </Card>

                <Card>
                    <CardContent className="p-6">
                        <div className="flex items-center">
                            <div className="p-3 rounded-lg bg-green-100">
                                <CheckCircleIcon className="h-6 w-6 text-green-600" />
                            </div>
                            <div className="ml-4">
                                <p className="text-sm font-medium text-gray-600">Total Paid</p>
                                <p className="text-2xl font-bold text-gray-900">${totalPaidAmount.toFixed(2)}</p>
                                <p className="text-xs text-gray-500">{paidFines.length} payments</p>
                            </div>
                        </div>
                    </CardContent>
                </Card>

                <Card>
                    <CardContent className="p-6">
                        <div className="flex items-center">
                            <div className="p-3 rounded-lg bg-blue-100">
                                <CurrencyDollarIcon className="h-6 w-6 text-blue-600" />
                            </div>
                            <div className="ml-4">
                                <p className="text-sm font-medium text-gray-600">All Time Total</p>
                                <p className="text-2xl font-bold text-gray-900">${(totalPendingAmount + totalPaidAmount).toFixed(2)}</p>
                                <p className="text-xs text-gray-500">Combined total</p>
                            </div>
                        </div>
                    </CardContent>
                </Card>
            </div>

            {/* Tabs */}
            <div className="border-b border-gray-200">
                <nav className="-mb-px flex space-x-8">
                    {tabs.map((tab) => (
                        <button
                            key={tab.id}
                            onClick={() => setActiveTab(tab.id as 'pending' | 'paid' | 'waived')}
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
                            {tab.amount !== undefined && (
                                <span className={`ml-1 py-0.5 px-2 rounded-full text-xs ${activeTab === tab.id
                                        ? 'bg-blue-200 text-blue-700'
                                        : 'bg-gray-200 text-gray-700'
                                    }`}>
                                    ${tab.amount.toFixed(2)}
                                </span>
                            )}
                        </button>
                    ))}
                </nav>
            </div>

            {/* Pending Fines Tab */}
            {activeTab === 'pending' && (
                <div className="space-y-6">
                    {pendingFines.length > 0 ? (
                        <>
                            <Card>
                                <CardHeader>
                                    <CardTitle>Pending Fines</CardTitle>
                                    <p className="text-sm text-gray-600 mt-1">
                                        These fines need to be paid before you can borrow more books.
                                    </p>
                                </CardHeader>
                                <CardContent>
                                    <div className="space-y-4">
                                        {pendingFines.map((fine) => (
                                            <div key={fine.fineId} className="flex items-center justify-between p-4 border rounded-lg bg-red-50">
                                                <div className="flex-1">
                                                    <h4 className="font-medium text-gray-900">{fine.bookTitle}</h4>
                                                    <p className="text-sm text-gray-600">Fine: {fine.fineNumber}</p>
                                                    <p className="text-xs text-gray-500">
                                                        Reason: {fine.reason}
                                                    </p>
                                                    <div className="flex items-center space-x-4 mt-2">
                                                        <div className="flex items-center text-xs text-gray-500">
                                                            <ClockIcon className="h-4 w-4 mr-1" />
                                                            Issued: {new Date(fine.issueDate).toLocaleDateString()}
                                                        </div>
                                                    </div>
                                                </div>
                                                <div className="flex items-center space-x-4">
                                                    <div className="text-right">
                                                        <p className="text-lg font-bold text-red-600">
                                                            ${fine.amount.toFixed(2)}
                                                        </p>
                                                        <p className="text-xs text-gray-500">Outstanding</p>
                                                    </div>
                                                    <button className="inline-flex items-center px-4 py-2 border border-transparent text-sm font-medium rounded-md text-white bg-blue-600 hover:bg-blue-700">
                                                        <CreditCardIcon className="h-4 w-4 mr-2" />
                                                        Pay Now
                                                    </button>
                                                </div>
                                            </div>
                                        ))}
                                    </div>
                                </CardContent>
                            </Card>

                            {/* Payment Options */}
                            {totalPendingAmount > 0 && (
                                <Card>
                                    <CardHeader>
                                        <CardTitle>Payment Options</CardTitle>
                                    </CardHeader>
                                    <CardContent>
                                        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                                            <button className="p-4 border rounded-lg hover:bg-gray-50 text-left">
                                                <div className="flex items-center">
                                                    <CreditCardIcon className="h-8 w-8 text-blue-600 mr-3" />
                                                    <div>
                                                        <h4 className="font-medium text-gray-900">Credit Card</h4>
                                                        <p className="text-sm text-gray-600">Pay securely with card</p>
                                                    </div>
                                                </div>
                                            </button>
                                            <button className="p-4 border rounded-lg hover:bg-gray-50 text-left">
                                                <div className="flex items-center">
                                                    <CurrencyDollarIcon className="h-8 w-8 text-green-600 mr-3" />
                                                    <div>
                                                        <h4 className="font-medium text-gray-900">Cash at Counter</h4>
                                                        <p className="text-sm text-gray-600">Pay in person</p>
                                                    </div>
                                                </div>
                                            </button>
                                        </div>
                                    </CardContent>
                                </Card>
                            )}
                        </>
                    ) : (
                        <Card>
                            <CardContent className="p-12 text-center">
                                <CheckCircleIcon className="h-12 w-12 text-green-400 mx-auto mb-4" />
                                <h3 className="text-lg font-medium text-gray-900 mb-2">No Pending Fines</h3>
                                <p className="text-gray-500">
                                    Great! You don't have any outstanding fines. Keep up the good work!
                                </p>
                            </CardContent>
                        </Card>
                    )}
                </div>
            )}

            {/* Paid Fines Tab */}
            {activeTab === 'paid' && (
                <div className="space-y-6">
                    {paidFines.length > 0 ? (
                        <Card>
                            <CardHeader>
                                <CardTitle>Payment History</CardTitle>
                            </CardHeader>
                            <CardContent>
                                <div className="space-y-4">
                                    {paidFines.map((fine) => (
                                        <div key={fine.fineId} className="flex items-center justify-between p-4 border rounded-lg bg-green-50">
                                            <div className="flex-1">
                                                <h4 className="font-medium text-gray-900">{fine.bookTitle}</h4>
                                                <p className="text-sm text-gray-600">Fine: {fine.fineNumber}</p>
                                                <p className="text-xs text-gray-500">
                                                    Reason: {fine.reason}
                                                </p>
                                                <div className="flex items-center space-x-4 mt-2">
                                                    <div className="flex items-center text-xs text-gray-500">
                                                        <ClockIcon className="h-4 w-4 mr-1" />
                                                        Issued: {new Date(fine.issueDate).toLocaleDateString()}
                                                    </div>
                                                    {fine.paymentDate && (
                                                        <div className="flex items-center text-xs text-gray-500">
                                                            <CheckCircleIcon className="h-4 w-4 mr-1" />
                                                            Paid: {new Date(fine.paymentDate).toLocaleDateString()}
                                                        </div>
                                                    )}
                                                </div>
                                            </div>
                                            <div className="flex items-center space-x-4">
                                                <div className="text-right">
                                                    <p className="text-lg font-bold text-green-600">
                                                        ${fine.amount.toFixed(2)}
                                                    </p>
                                                    <p className="text-xs text-gray-500">
                                                        {fine.paymentMethod || 'Paid'}
                                                    </p>
                                                </div>
                                                <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-green-100 text-green-800">
                                                    Paid
                                                </span>
                                            </div>
                                        </div>
                                    ))}
                                </div>

                                {/* Pagination Info */}
                                {fineHistory?.pagination && (
                                    <div className="flex items-center justify-between mt-6 pt-6 border-t">
                                        <div className="text-sm text-gray-500">
                                            Showing {paidFines.length} of {fineHistory.pagination.totalItems} entries
                                        </div>
                                        <div className="flex items-center space-x-2">
                                            <button
                                                disabled={!fineHistory.pagination.hasPreviousPage}
                                                className="px-3 py-1 text-sm border rounded-md disabled:opacity-50 disabled:cursor-not-allowed hover:bg-gray-50"
                                            >
                                                Previous
                                            </button>
                                            <span className="px-3 py-1 text-sm">
                                                Page {fineHistory.pagination.currentPage} of {fineHistory.pagination.totalPages}
                                            </span>
                                            <button
                                                disabled={!fineHistory.pagination.hasNextPage}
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
                                <CurrencyDollarIcon className="h-12 w-12 text-gray-400 mx-auto mb-4" />
                                <h3 className="text-lg font-medium text-gray-900 mb-2">No Payment History</h3>
                                <p className="text-gray-500">
                                    You haven't paid any fines yet. Keep returning books on time!
                                </p>
                            </CardContent>
                        </Card>
                    )}
                </div>
            )}

            {/* Waived Fines Tab */}
            {activeTab === 'waived' && (
                <div className="space-y-6">
                    {waivedFines.length > 0 ? (
                        <Card>
                            <CardHeader>
                                <CardTitle>Waived Fines</CardTitle>
                            </CardHeader>
                            <CardContent>
                                <div className="space-y-4">
                                    {waivedFines.map((fine) => (
                                        <div key={fine.fineId} className="flex items-center justify-between p-4 border rounded-lg bg-blue-50">
                                            <div className="flex-1">
                                                <h4 className="font-medium text-gray-900">{fine.bookTitle}</h4>
                                                <p className="text-sm text-gray-600">Fine: {fine.fineNumber}</p>
                                                <p className="text-xs text-gray-500">
                                                    Reason: {fine.reason}
                                                </p>
                                                <div className="flex items-center space-x-4 mt-2">
                                                    <div className="flex items-center text-xs text-gray-500">
                                                        <ClockIcon className="h-4 w-4 mr-1" />
                                                        Issued: {new Date(fine.issueDate).toLocaleDateString()}
                                                    </div>
                                                </div>
                                            </div>
                                            <div className="flex items-center space-x-4">
                                                <div className="text-right">
                                                    <p className="text-lg font-bold text-blue-600">
                                                        ${fine.amount.toFixed(2)}
                                                    </p>
                                                    <p className="text-xs text-gray-500">Waived</p>
                                                </div>
                                                <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-blue-100 text-blue-800">
                                                    Waived
                                                </span>
                                            </div>
                                        </div>
                                    ))}
                                </div>

                                {/* Pagination Info */}
                                {fineHistory?.pagination && (
                                    <div className="flex items-center justify-between mt-6 pt-6 border-t">
                                        <div className="text-sm text-gray-500">
                                            Showing {waivedFines.length} of {fineHistory.pagination.totalItems} entries
                                        </div>
                                        <div className="flex items-center space-x-2">
                                            <button
                                                disabled={!fineHistory.pagination.hasPreviousPage}
                                                className="px-3 py-1 text-sm border rounded-md disabled:opacity-50 disabled:cursor-not-allowed hover:bg-gray-50"
                                            >
                                                Previous
                                            </button>
                                            <span className="px-3 py-1 text-sm">
                                                Page {fineHistory.pagination.currentPage} of {fineHistory.pagination.totalPages}
                                            </span>
                                            <button
                                                disabled={!fineHistory.pagination.hasNextPage}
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
                                <h3 className="text-lg font-medium text-gray-900 mb-2">No Waived Fines</h3>
                                <p className="text-gray-500">
                                    You haven't had any fines waived.
                                </p>
                            </CardContent>
                        </Card>
                    )}
                </div>
            )}
        </div>
    )
}


