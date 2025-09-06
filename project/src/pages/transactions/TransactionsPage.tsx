import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { transactionsApi } from '@/services/api'
import { useAuthStore } from '@/stores/authStore'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/Card'
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@/components/ui/Table'
import Button from '@/components/ui/Button'
import Badge from '@/components/ui/Badge'
import Pagination from '@/components/ui/Pagination'
import LoadingSpinner from '@/components/ui/LoadingSpinner'
import { TransactionStatus, TransactionType } from '@/types'
import { Link } from 'react-router-dom'
import { PlusIcon } from '@heroicons/react/24/outline'
import toast from 'react-hot-toast'
import TransactionForm, { TransactionFormData } from '@/components/forms/TransactionForm'

export default function TransactionsPage() {
  const { user } = useAuthStore()
  const queryClient = useQueryClient()
  const [page, setPage] = useState(1)
  const [pageSize] = useState(20)
  const [activeTab, setActiveTab] = useState<'all' | 'active' | 'overdue'>('all')
  const [showNewTransactionModal, setShowNewTransactionModal] = useState(false)

  // Check if user is a librarian
  const isLibrarian = user?.userType === 'Librarian' || user?.roles?.includes('Librarian')

  // Mutations for transaction actions
  const returnMutation = useMutation({
    mutationFn: transactionsApi.returnBook,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['transactions'] })
      toast.success('Book returned successfully!')
    },
    onError: () => {
      toast.error('Failed to return book. Please try again.')
    },
  })

  const renewMutation = useMutation({
    mutationFn: transactionsApi.renewBook,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['transactions'] })
      toast.success('Book renewed successfully!')
    },
    onError: () => {
      toast.error('Failed to renew book. Please try again.')
    },
  })

  const createTransactionMutation = useMutation({
    mutationFn: (data: TransactionFormData) =>
      transactionsApi.borrowBook({
        bookId: data.bookId,
        memberId: data.memberId,
        days: data.days,
        notes: data.notes
      }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['transactions'] })
      queryClient.invalidateQueries({ queryKey: ['books'] })
      queryClient.invalidateQueries({ queryKey: ['members'] })
      setShowNewTransactionModal(false)
      toast.success('Transaction created successfully!')
    },
    onError: () => {
      toast.error('Failed to create transaction. Please try again.')
    },
  })

  const { data: transactionsData, isLoading } = useQuery({
    queryKey: ['transactions', activeTab, page, pageSize],
    queryFn: () => {
      switch (activeTab) {
        case 'active':
          return transactionsApi.getActive({ page, pageSize })
        case 'overdue':
          return transactionsApi.getOverdue({ page, pageSize })
        default:
          return transactionsApi.getAll({ page, pageSize })
      }
    },
  })

  // Normalize possible numeric enum values coming from backend
  const normalizeStatus = (status: any): TransactionStatus => {
    if (typeof status === 'string') return status as TransactionStatus
    switch (status) {
      case 0: return TransactionStatus.Active
      case 1: return TransactionStatus.Borrowed
      case 2: return TransactionStatus.Returned
      case 3: return TransactionStatus.Overdue
      case 4: return TransactionStatus.Lost
      case 5: return TransactionStatus.Damaged
      default: return TransactionStatus.Active
    }
  }

  const normalizeType = (type: any): TransactionType => {
    if (typeof type === 'string') return type as TransactionType
    switch (type) {
      case 0: return TransactionType.Borrow
      case 1: return TransactionType.Checkout
      case 2: return TransactionType.Return
      case 3: return TransactionType.Renewal
      case 4: return TransactionType.Lost
      case 5: return TransactionType.Damaged
      default: return TransactionType.Checkout
    }
  }

  const getStatusBadge = (status: TransactionStatus) => {
    const variants = {
      [TransactionStatus.Active]: 'info',
      [TransactionStatus.Borrowed]: 'info',
      [TransactionStatus.Returned]: 'success',
      [TransactionStatus.Overdue]: 'error',
      [TransactionStatus.Lost]: 'error',
      [TransactionStatus.Damaged]: 'warning',
    } as const

    return <Badge variant={variants[status]}>{status}</Badge>
  }

  const getTypeBadge = (type: TransactionType) => {
    const variants = {
      [TransactionType.Borrow]: 'info',
      [TransactionType.Checkout]: 'info',
      [TransactionType.Return]: 'success',
      [TransactionType.Renewal]: 'warning',
      [TransactionType.Lost]: 'error',
      [TransactionType.Damaged]: 'warning',
    } as const

    return <Badge variant={variants[type]}>{type}</Badge>
  }

  const tabs = [
    { key: 'all', label: 'All Transactions', count: 0 },
    { key: 'active', label: 'Active', count: 0 },
    ...(isLibrarian ? [{ key: 'overdue', label: 'Overdue', count: 0 }] : []),
  ]

  if (isLoading) {
    return (
      <div className="flex items-center justify-center h-64">
        <LoadingSpinner size="lg" />
      </div>
    )
  }

  return (
    <div className="space-y-6">
      <div className="flex justify-between items-center">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">Transactions</h1>
          <p className="mt-1 text-sm text-gray-500">
            Manage book borrowing, returns, and renewals
          </p>
        </div>
        {isLibrarian && (
          <Button onClick={() => setShowNewTransactionModal(true)}>
            <PlusIcon className="h-4 w-4 mr-2" />
            New Transaction
          </Button>
        )}
      </div>

      {/* Tabs */}
      <div className="border-b border-gray-200">
        <nav className="-mb-px flex space-x-8">
          {tabs.map((tab) => (
            <button
              key={tab.key}
              onClick={() => setActiveTab(tab.key as any)}
              className={`py-2 px-1 border-b-2 font-medium text-sm ${activeTab === tab.key
                ? 'border-primary-500 text-primary-600'
                : 'border-transparent text-gray-500 hover:text-gray-700 hover:border-gray-300'
                }`}
            >
              {tab.label}
              {tab.count > 0 && (
                <span className="ml-2 bg-gray-100 text-gray-900 py-0.5 px-2.5 rounded-full text-xs">
                  {tab.count}
                </span>
              )}
            </button>
          ))}
        </nav>
      </div>

      {/* Transactions Table */}
      <Card>
        <CardHeader>
          <CardTitle>
            {activeTab === 'all' && 'All Transactions'}
            {activeTab === 'active' && 'Active Transactions'}
            {activeTab === 'overdue' && 'Overdue Transactions'}
            {' '}({transactionsData?.totalCount || 0})
          </CardTitle>
        </CardHeader>
        <CardContent className="p-0">
          <Table>
            <TableHeader>
              <TableRow>
                <TableHead>Transaction #</TableHead>
                <TableHead>Book</TableHead>
                <TableHead>Member</TableHead>
                <TableHead>Type</TableHead>
                <TableHead>Checkout Date</TableHead>
                <TableHead>Due Date</TableHead>
                <TableHead>Status</TableHead>
                <TableHead>Actions</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {transactionsData?.items.map((transaction) => (
                <TableRow key={transaction.id}>
                  <TableCell className="font-mono text-sm">
                    {transaction.transactionNumber}
                  </TableCell>
                  <TableCell>
                    <Link
                      to={`/books/${transaction.bookId}`}
                      className="font-medium text-gray-900 hover:text-primary-600"
                    >
                      {transaction.bookTitle}
                    </Link>
                  </TableCell>
                  <TableCell>
                    <Link
                      to={`/members/${transaction.memberId}`}
                      className="font-medium text-gray-900 hover:text-primary-600"
                    >
                      {transaction.memberName}
                    </Link>
                  </TableCell>
                  <TableCell>{getTypeBadge(normalizeType(transaction.type))}</TableCell>
                  <TableCell>
                    {new Date(transaction.checkoutDate).toLocaleDateString()}
                  </TableCell>
                  <TableCell>
                    <span className={new Date(transaction.dueDate) < new Date() ? 'text-red-600 font-medium' : ''}>
                      {new Date(transaction.dueDate).toLocaleDateString()}
                    </span>
                  </TableCell>
                  <TableCell>{getStatusBadge(normalizeStatus(transaction.status))}</TableCell>
                  <TableCell>
                    <div className="flex space-x-2">
                      {/* Return butonunu göster (Active veya Borrowed status için) */}
                      {(() => {
                        const st = normalizeStatus(transaction.status)
                        return st === TransactionStatus.Active || st === TransactionStatus.Borrowed
                      })() && (
                          <>
                            <Button
                              size="sm"
                              variant="outline"
                              onClick={() => returnMutation.mutate({ transactionId: transaction.id })}
                              disabled={returnMutation.isPending}
                            >
                              {returnMutation.isPending ? 'Returning...' : 'Return'}
                            </Button>
                            <Button
                              size="sm"
                              variant="ghost"
                              onClick={() => renewMutation.mutate({ transactionId: transaction.id, additionalDays: 14 })}
                              disabled={renewMutation.isPending}
                            >
                              {renewMutation.isPending ? 'Renewing...' : 'Renew'}
                            </Button>
                          </>
                        )}
                      <Link to={`/books/${transaction.bookId}`}>
                        <Button size="sm" variant="ghost">
                          View Book
                        </Button>
                      </Link>
                    </div>
                  </TableCell>
                </TableRow>
              ))}
            </TableBody>
          </Table>

          {transactionsData && (
            <Pagination
              currentPage={page}
              totalPages={Math.ceil(transactionsData.totalCount / pageSize)}
              onPageChange={setPage}
              totalItems={transactionsData.totalCount}
              itemsPerPage={pageSize}
            />
          )}
        </CardContent>
      </Card>

      {/* New Transaction Modal */}
      <TransactionForm
        isOpen={showNewTransactionModal}
        onClose={() => setShowNewTransactionModal(false)}
        onSave={(data) => createTransactionMutation.mutate(data)}
      />
    </div>
  )
}