import { useQuery } from '@tanstack/react-query'
import { memberApi } from '@/services/api'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/Card'
import LoadingSpinner from '@/components/ui/LoadingSpinner'
import {
    BookOpenIcon,
    CalendarIcon,
    ClockIcon,
    CheckCircleIcon,
    ExclamationTriangleIcon,
    CurrencyDollarIcon,
} from '@heroicons/react/24/outline'
import { useState } from 'react'

export default function MemberTransactionsPage() {
    const [activeTab, setActiveTab] = useState<'current' | 'history'>('current')

    const { data: transactionHistory, isLoading } = useQuery({
        queryKey: ['member-transactions'],
        queryFn: () => memberApi.getTransactionHistory(),
    })

    if (isLoading) {
        return (
            <div className="flex items-center justify-center h-64">
                <LoadingSpinner size="lg" />
            </div>
        )
    }

    const currentBorrowings = transactionHistory?.currentBorrowings || []
    const returnedBooks = transactionHistory?.returnedBooks || []

    const tabs = [
        { id: 'current', name: 'Currently Borrowed', count: currentBorrowings.length },
        { id: 'history', name: 'Borrowing History', count: returnedBooks.length },
    ]

    return (
        <div className="space-y-6">
            <div>
                <h1 className="text-2xl font-bold text-gray-900">My Transactions</h1>
                <p className="mt-1 text-sm text-gray-500">
                    Track your current borrowings and borrowing history.
                </p>
            </div>

            {/* Tabs */}
            <div className="border-b border-gray-200">
                <nav className="-mb-px flex space-x-8">
                    {tabs.map((tab) => (
                        <button
                            key={tab.id}
                            onClick={() => setActiveTab(tab.id as 'current' | 'history')}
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

            {/* Current Borrowings Tab */}
            {activeTab === 'current' && (
                <div className="space-y-6">
                    {currentBorrowings.length > 0 ? (
                        <>
                            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
                                {/* Summary Cards */}
                                <Card>
                                    <CardContent className="p-6">
                                        <div className="flex items-center">
                                            <div className="p-3 rounded-lg bg-blue-100">
                                                <BookOpenIcon className="h-6 w-6 text-blue-600" />
                                            </div>
                                            <div className="ml-4">
                                                <p className="text-sm font-medium text-gray-600">Currently Borrowed</p>
                                                <p className="text-2xl font-bold text-gray-900">{currentBorrowings.length}</p>
                                            </div>
                                        </div>
                                    </CardContent>
                                </Card>

                                <Card>
                                    <CardContent className="p-6">
                                        <div className="flex items-center">
                                            <div className="p-3 rounded-lg bg-red-100">
                                                <ExclamationTriangleIcon className="h-6 w-6 text-red-600" />
                                            </div>
                                            <div className="ml-4">
                                                <p className="text-sm font-medium text-gray-600">Overdue</p>
                                                <p className="text-2xl font-bold text-gray-900">
                                                    {currentBorrowings.filter(b => b.isOverdue).length}
                                                </p>
                                            </div>
                                        </div>
                                    </CardContent>
                                </Card>

                                <Card>
                                    <CardContent className="p-6">
                                        <div className="flex items-center">
                                            <div className="p-3 rounded-lg bg-yellow-100">
                                                <CurrencyDollarIcon className="h-6 w-6 text-yellow-600" />
                                            </div>
                                            <div className="ml-4">
                                                <p className="text-sm font-medium text-gray-600">Total Fines</p>
                                                <p className="text-2xl font-bold text-gray-900">
                                                    ${currentBorrowings.reduce((sum, b) => sum + b.fineAmount, 0).toFixed(2)}
                                                </p>
                                            </div>
                                        </div>
                                    </CardContent>
                                </Card>
                            </div>

                            {/* Current Borrowings List */}
                            <Card>
                                <CardHeader>
                                    <CardTitle>Currently Borrowed Books</CardTitle>
                                </CardHeader>
                                <CardContent>
                                    <div className="space-y-4">
                                        {currentBorrowings.map((borrowing) => (
                                            <div key={borrowing.transactionId} className="flex items-center justify-between p-4 border rounded-lg">
                                                <div className="flex-1">
                                                    <h4 className="font-medium text-gray-900">{borrowing.bookTitle}</h4>
                                                    <p className="text-sm text-gray-600">by {borrowing.bookAuthor}</p>
                                                    <p className="text-xs text-gray-500">
                                                        Transaction: {borrowing.transactionNumber}
                                                    </p>
                                                    <div className="flex items-center space-x-4 mt-2">
                                                        <div className="flex items-center text-xs text-gray-500">
                                                            <CalendarIcon className="h-4 w-4 mr-1" />
                                                            Borrowed: {new Date(borrowing.borrowDate).toLocaleDateString()}
                                                        </div>
                                                        <div className="flex items-center text-xs text-gray-500">
                                                            <ClockIcon className="h-4 w-4 mr-1" />
                                                            Due: {new Date(borrowing.dueDate).toLocaleDateString()}
                                                        </div>
                                                    </div>
                                                </div>
                                                <div className="flex items-center space-x-4">
                                                    {borrowing.isOverdue ? (
                                                        <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-red-100 text-red-800">
                                                            {borrowing.daysOverdue} days overdue
                                                        </span>
                                                    ) : (
                                                        <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-green-100 text-green-800">
                                                            Due in {Math.ceil((new Date(borrowing.dueDate).getTime() - new Date().getTime()) / (1000 * 60 * 60 * 24))} days
                                                        </span>
                                                    )}
                                                    <div className="text-right">
                                                        <p className="text-sm font-medium text-gray-900">
                                                            ${borrowing.fineAmount.toFixed(2)}
                                                        </p>
                                                        <p className="text-xs text-gray-500">Fine</p>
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
                                <BookOpenIcon className="h-12 w-12 text-gray-400 mx-auto mb-4" />
                                <h3 className="text-lg font-medium text-gray-900 mb-2">No Current Borrowings</h3>
                                <p className="text-gray-500 mb-6">
                                    You don't have any books currently borrowed. Visit the books section to find something to read!
                                </p>
                                <button className="inline-flex items-center px-4 py-2 border border-transparent text-sm font-medium rounded-md text-white bg-blue-600 hover:bg-blue-700">
                                    Browse Books
                                </button>
                            </CardContent>
                        </Card>
                    )}
                </div>
            )}

            {/* Borrowing History Tab */}
            {activeTab === 'history' && (
                <div className="space-y-6">
                    {returnedBooks.length > 0 ? (
                        <Card>
                            <CardHeader>
                                <CardTitle>Borrowing History</CardTitle>
                            </CardHeader>
                            <CardContent>
                                <div className="space-y-4">
                                    {returnedBooks.map((book) => (
                                        <div key={book.transactionId} className="flex items-center justify-between p-4 border rounded-lg">
                                            <div className="flex-1">
                                                <h4 className="font-medium text-gray-900">{book.bookTitle}</h4>
                                                <p className="text-sm text-gray-600">by {book.bookAuthor}</p>
                                                <p className="text-xs text-gray-500">
                                                    Transaction: {book.transactionNumber}
                                                </p>
                                                <div className="flex items-center space-x-4 mt-2">
                                                    <div className="flex items-center text-xs text-gray-500">
                                                        <CalendarIcon className="h-4 w-4 mr-1" />
                                                        Borrowed: {new Date(book.borrowDate).toLocaleDateString()}
                                                    </div>
                                                    {book.returnDate && (
                                                        <div className="flex items-center text-xs text-gray-500">
                                                            <CheckCircleIcon className="h-4 w-4 mr-1" />
                                                            Returned: {new Date(book.returnDate).toLocaleDateString()}
                                                        </div>
                                                    )}
                                                    <div className="flex items-center text-xs text-gray-500">
                                                        <ClockIcon className="h-4 w-4 mr-1" />
                                                        Due: {new Date(book.dueDate).toLocaleDateString()}
                                                    </div>
                                                </div>
                                            </div>
                                            <div className="flex items-center space-x-4">
                                                {book.isOverdue ? (
                                                    <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-red-100 text-red-800">
                                                        Returned {book.daysOverdue} days late
                                                    </span>
                                                ) : (
                                                    <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-green-100 text-green-800">
                                                        Returned on time
                                                    </span>
                                                )}
                                                <div className="text-right">
                                                    <p className="text-sm font-medium text-gray-900">
                                                        ${book.fineAmount.toFixed(2)}
                                                    </p>
                                                    <p className="text-xs text-gray-500">Fine</p>
                                                </div>
                                            </div>
                                        </div>
                                    ))}
                                </div>

                                {/* Pagination Info */}
                                {transactionHistory?.pagination && (
                                    <div className="flex items-center justify-between mt-6 pt-6 border-t">
                                        <div className="text-sm text-gray-500">
                                            Showing {returnedBooks.length} of {transactionHistory.pagination.totalItems} entries
                                        </div>
                                        <div className="flex items-center space-x-2">
                                            <button
                                                disabled={!transactionHistory.pagination.hasPreviousPage}
                                                className="px-3 py-1 text-sm border rounded-md disabled:opacity-50 disabled:cursor-not-allowed hover:bg-gray-50"
                                            >
                                                Previous
                                            </button>
                                            <span className="px-3 py-1 text-sm">
                                                Page {transactionHistory.pagination.currentPage} of {transactionHistory.pagination.totalPages}
                                            </span>
                                            <button
                                                disabled={!transactionHistory.pagination.hasNextPage}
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
                                <ClockIcon className="h-12 w-12 text-gray-400 mx-auto mb-4" />
                                <h3 className="text-lg font-medium text-gray-900 mb-2">No Borrowing History</h3>
                                <p className="text-gray-500">
                                    You haven't borrowed any books yet. Start exploring our collection!
                                </p>
                            </CardContent>
                        </Card>
                    )}
                </div>
            )}
        </div>
    )
}


