import { useQuery } from '@tanstack/react-query'
import { dashboardApi, memberApi } from '@/services/api'
import { useAuthStore } from '@/stores/authStore'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/Card'
import LoadingSpinner from '@/components/ui/LoadingSpinner'
import {
  BookOpenIcon,
  UsersIcon,
  ArrowsRightLeftIcon,
  ExclamationTriangleIcon,
  CurrencyDollarIcon,
  CalendarDaysIcon,
  StarIcon,
  ClockIcon,
  CheckCircleIcon,
  XCircleIcon,
  CalendarIcon,
} from '@heroicons/react/24/outline'
import { BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer } from 'recharts'

// Librarian Dashboard Component
function LibrarianDashboard() {
  const { data: overview, isLoading } = useQuery({
    queryKey: ['dashboard-overview'],
    queryFn: dashboardApi.getOverview,
  })

  const { data: circulationStats } = useQuery({
    queryKey: ['circulation-stats'],
    queryFn: () => dashboardApi.getCirculationStats(),
  })

  const { data: categoryStats } = useQuery({
    queryKey: ['category-stats'],
    queryFn: dashboardApi.getCategoryStats,
  })

  // Additional dashboard queries
  const { data: overdueSummary } = useQuery({
    queryKey: ['overdue-summary'],
    queryFn: dashboardApi.getOverdueSummary,
  })

  const { data: fineSummary } = useQuery({
    queryKey: ['fine-summary'],
    queryFn: dashboardApi.getFineSummary,
  })

  if (isLoading) {
    return (
      <div className="flex items-center justify-center h-64">
        <LoadingSpinner size="lg" />
      </div>
    )
  }

  const stats = [
    {
      name: 'Total Books',
      value: overview?.totalBooks || 0,
      icon: BookOpenIcon,
      color: 'text-blue-600',
      bgColor: 'bg-blue-100',
    },
    {
      name: 'Available Books',
      value: overview?.availableBooks || 0,
      icon: CheckCircleIcon,
      color: 'text-green-600',
      bgColor: 'bg-green-100',
    },
    {
      name: 'Active Members',
      value: overview?.activeMembers || 0,
      icon: UsersIcon,
      color: 'text-emerald-600',
      bgColor: 'bg-emerald-100',
    },
    {
      name: 'Active Transactions',
      value: overview?.totalTransactions || 0,
      icon: ArrowsRightLeftIcon,
      color: 'text-purple-600',
      bgColor: 'bg-purple-100',
    },
    {
      name: 'Overdue Books',
      value: overdueSummary?.totalOverdueBooks || 0,
      icon: ExclamationTriangleIcon,
      color: 'text-red-600',
      bgColor: 'bg-red-100',
      urgent: (overdueSummary?.totalOverdueBooks || 0) > 0,
    },
    {
      name: 'Pending Fines',
      value: `$${fineSummary?.pendingAmount || 0}`,
      icon: CurrencyDollarIcon,
      color: 'text-yellow-600',
      bgColor: 'bg-yellow-100',
      urgent: (fineSummary?.pendingAmount || 0) > 0,
    },
    {
      name: 'Active Reservations',
      value: overview?.activeReservations || 0,
      icon: CalendarDaysIcon,
      color: 'text-indigo-600',
      bgColor: 'bg-indigo-100',
    },
    {
      name: 'Books Returned Today',
      value: circulationStats?.totalReturns || 0,
      icon: CheckCircleIcon,
      color: 'text-teal-600',
      bgColor: 'bg-teal-100',
    },
  ]

  const mockChartData = [
    { name: 'Jan', checkouts: 120, returns: 110 },
    { name: 'Feb', checkouts: 150, returns: 140 },
    { name: 'Mar', checkouts: 180, returns: 170 },
    { name: 'Apr', checkouts: 200, returns: 190 },
    { name: 'May', checkouts: 170, returns: 180 },
    { name: 'Jun', checkouts: 190, returns: 185 },
  ]

  return (
    <div className="space-y-8">
      <div>
        <h1 className="text-2xl font-bold text-gray-900">Library Dashboard</h1>
        <p className="mt-1 text-sm text-gray-500">
          Welcome back! Here's what's happening in your library today.
        </p>
      </div>

      {/* Stats Grid */}
      <div className="grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-3">
        {stats.map((stat) => (
          <Card key={stat.name} className={`hover:shadow-md transition-shadow ${stat.urgent ? 'ring-2 ring-red-200' : ''}`}>
            <CardContent className="p-6">
              <div className="flex items-center">
                <div className={`p-3 rounded-lg ${stat.bgColor} ${stat.urgent ? 'ring-2 ring-red-300' : ''}`}>
                  <stat.icon className={`h-6 w-6 ${stat.color}`} />
                </div>
                <div className="ml-4">
                  <div className="flex items-center">
                    <p className="text-sm font-medium text-gray-600">{stat.name}</p>
                    {stat.urgent && (
                      <span className="ml-2 inline-flex items-center px-2 py-0.5 rounded-full text-xs font-medium bg-red-100 text-red-800">
                        Attention
                      </span>
                    )}
                  </div>
                  <p className={`text-2xl font-bold ${stat.urgent ? 'text-red-600' : 'text-gray-900'}`}>
                    {stat.value}
                  </p>
                </div>
              </div>
            </CardContent>
          </Card>
        ))}
      </div>

      {/* Charts */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        <Card>
          <CardHeader>
            <CardTitle>Monthly Circulation</CardTitle>
          </CardHeader>
          <CardContent>
            <ResponsiveContainer width="100%" height={300}>
              <BarChart data={mockChartData}>
                <CartesianGrid strokeDasharray="3 3" />
                <XAxis dataKey="name" />
                <YAxis />
                <Tooltip />
                <Bar dataKey="checkouts" fill="#3B82F6" name="Checkouts" />
                <Bar dataKey="returns" fill="#10B981" name="Returns" />
              </BarChart>
            </ResponsiveContainer>
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>Recent Activities</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="space-y-4">
              {overview?.recentActivities?.map((activity) => (
                <div key={activity.id} className="flex items-center space-x-4 p-4 bg-gray-50 rounded-lg">
                  <div className="flex-1">
                    <p className="text-sm font-medium text-gray-900">{activity.description}</p>
                    <p className="text-xs text-gray-500">
                      {activity.userName} • {new Date(activity.timestamp).toLocaleString()}
                    </p>
                  </div>
                  <div className="text-xs text-gray-500">{activity.status}</div>
                </div>
              )) || (
                  <p className="text-gray-500 text-center py-8">No recent activities</p>
                )}
            </div>
          </CardContent>
        </Card>

        {/* Critical Alerts */}
        {(overdueSummary?.totalOverdueBooks > 0 || fineSummary?.pendingAmount > 0) && (
          <Card className="border-red-200">
            <CardHeader>
              <CardTitle className="text-red-800">⚠️ Critical Alerts</CardTitle>
            </CardHeader>
            <CardContent>
              <div className="space-y-4">
                {overdueSummary?.totalOverdueBooks > 0 && (
                  <div className="flex items-center justify-between p-4 bg-red-50 border border-red-200 rounded-lg">
                    <div className="flex items-center">
                      <ExclamationTriangleIcon className="h-5 w-5 text-red-600 mr-3" />
                      <div>
                        <p className="font-medium text-red-800">
                          {overdueSummary.totalOverdueBooks} Overdue Books
                        </p>
                        <p className="text-sm text-red-600">
                          ${overdueSummary.totalFines} in fines
                        </p>
                      </div>
                    </div>
                    <Button size="sm" variant="outline" className="border-red-300 text-red-700 hover:bg-red-50">
                      View Details
                    </Button>
                  </div>
                )}

                {fineSummary?.pendingAmount > 0 && (
                  <div className="flex items-center justify-between p-4 bg-yellow-50 border border-yellow-200 rounded-lg">
                    <div className="flex items-center">
                      <CurrencyDollarIcon className="h-5 w-5 text-yellow-600 mr-3" />
                      <div>
                        <p className="font-medium text-yellow-800">
                          ${fineSummary.pendingAmount} Pending Fines
                        </p>
                        <p className="text-sm text-yellow-600">
                          {fineSummary.pendingFinesCount} outstanding fines
                        </p>
                      </div>
                    </div>
                    <Button size="sm" variant="outline" className="border-yellow-300 text-yellow-700 hover:bg-yellow-50">
                      View Details
                    </Button>
                  </div>
                )}
              </div>
            </CardContent>
          </Card>
        )}

        {/* Quick Actions for Librarians */}
        <Card>
          <CardHeader>
            <CardTitle>Quick Actions</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
              <button className="p-4 border rounded-lg hover:bg-gray-50 text-left transition-colors">
                <div className="flex items-center">
                  <BookOpenIcon className="h-8 w-8 text-blue-600 mr-3" />
                  <div>
                    <h4 className="font-medium text-gray-900">New Transaction</h4>
                    <p className="text-sm text-gray-600">Lend a book</p>
                  </div>
                </div>
              </button>

              <button className="p-4 border rounded-lg hover:bg-gray-50 text-left transition-colors">
                <div className="flex items-center">
                  <UsersIcon className="h-8 w-8 text-green-600 mr-3" />
                  <div>
                    <h4 className="font-medium text-gray-900">Add Member</h4>
                    <p className="text-sm text-gray-600">Register new member</p>
                  </div>
                </div>
              </button>

              <button className="p-4 border rounded-lg hover:bg-gray-50 text-left transition-colors">
                <div className="flex items-center">
                  <ExclamationTriangleIcon className="h-8 w-8 text-red-600 mr-3" />
                  <div>
                    <h4 className="font-medium text-gray-900">Overdue Books</h4>
                    <p className="text-sm text-gray-600">Check overdue items</p>
                  </div>
                </div>
              </button>

              <button className="p-4 border rounded-lg hover:bg-gray-50 text-left transition-colors">
                <div className="flex items-center">
                  <CalendarIcon className="h-8 w-8 text-purple-600 mr-3" />
                  <div>
                    <h4 className="font-medium text-gray-900">Reservations</h4>
                    <p className="text-sm text-gray-600">Manage reservations</p>
                  </div>
                </div>
              </button>
            </div>
          </CardContent>
        </Card>
      </div>
    </div>
  )
}

// Member Dashboard Component
function MemberDashboard() {
  const { data: memberDashboard, isLoading } = useQuery({
    queryKey: ['member-dashboard'],
    queryFn: memberApi.getDashboard,
  })

  if (isLoading) {
    return (
      <div className="flex items-center justify-center h-64">
        <LoadingSpinner size="lg" />
      </div>
    )
  }

  const profile = memberDashboard?.profile
  const stats = memberDashboard?.stats

  const memberStats = [
    {
      name: 'Currently Borrowed',
      value: stats?.currentlyBorrowedBooks || 0,
      icon: BookOpenIcon,
      color: 'text-blue-600',
      bgColor: 'bg-blue-100',
    },
    {
      name: 'Active Reservations',
      value: stats?.activeReservations || 0,
      icon: CalendarDaysIcon,
      color: 'text-purple-600',
      bgColor: 'bg-purple-100',
    },
    {
      name: 'Overdue Books',
      value: stats?.overdueBooks || 0,
      icon: ExclamationTriangleIcon,
      color: 'text-red-600',
      bgColor: 'bg-red-100',
    },
    {
      name: 'Current Fines',
      value: `$${stats?.currentFines || 0}`,
      icon: CurrencyDollarIcon,
      color: 'text-yellow-600',
      bgColor: 'bg-yellow-100',
    },
    {
      name: 'Books Returned On Time',
      value: stats?.booksReturnedOnTime || 0,
      icon: CheckCircleIcon,
      color: 'text-green-600',
      bgColor: 'bg-green-100',
    },
    {
      name: 'Reviews Written',
      value: stats?.totalReviewsWritten || 0,
      icon: StarIcon,
      color: 'text-indigo-600',
      bgColor: 'bg-indigo-100',
    },
  ]

  return (
    <div className="space-y-8">
      <div>
        <h1 className="text-2xl font-bold text-gray-900">My Library Dashboard</h1>
        <p className="mt-1 text-sm text-gray-500">
          Welcome back, {profile?.firstName}! Here's your library activity overview.
        </p>
      </div>

      {/* Membership Info */}
      <Card>
        <CardHeader>
          <CardTitle>Membership Information</CardTitle>
        </CardHeader>
        <CardContent>
          <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
            <div>
              <p className="text-sm text-gray-500">Membership Number</p>
              <p className="font-medium">{profile?.membershipNumber}</p>
            </div>
            <div>
              <p className="text-sm text-gray-500">Membership Type</p>
              <p className="font-medium">{profile?.membershipType}</p>
            </div>
            <div>
              <p className="text-sm text-gray-500">Status</p>
              <p className={`font-medium ${profile?.status === 'Active' ? 'text-green-600' : 'text-red-600'}`}>
                {profile?.status}
              </p>
            </div>
            <div>
              <p className="text-sm text-gray-500">Books Allowed</p>
              <p className="font-medium">{profile?.maxBooksAllowed}</p>
            </div>
            <div>
              <p className="text-sm text-gray-500">Currently Borrowed</p>
              <p className="font-medium">{profile?.currentBooksCount}</p>
            </div>
            <div>
              <p className="text-sm text-gray-500">Outstanding Fines</p>
              <p className={`font-medium ${profile?.totalFinesOwed > 0 ? 'text-red-600' : 'text-green-600'}`}>
                ${profile?.totalFinesOwed}
              </p>
            </div>
          </div>
        </CardContent>
      </Card>

      {/* Stats Grid */}
      <div className="grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-3">
        {memberStats.map((stat) => (
          <Card key={stat.name} className="hover:shadow-md transition-shadow">
            <CardContent className="p-6">
              <div className="flex items-center">
                <div className={`p-3 rounded-lg ${stat.bgColor}`}>
                  <stat.icon className={`h-6 w-6 ${stat.color}`} />
                </div>
                <div className="ml-4">
                  <p className="text-sm font-medium text-gray-600">{stat.name}</p>
                  <p className="text-2xl font-bold text-gray-900">{stat.value}</p>
                </div>
              </div>
            </CardContent>
          </Card>
        ))}
      </div>

      {/* Current Borrowings */}
      {memberDashboard?.currentBorrowings && memberDashboard.currentBorrowings.length > 0 && (
        <Card>
          <CardHeader>
            <CardTitle>Currently Borrowed Books</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="space-y-4">
              {memberDashboard.currentBorrowings.map((borrowing) => (
                <div key={borrowing.transactionId} className="flex items-center justify-between p-4 bg-gray-50 rounded-lg">
                  <div className="flex-1">
                    <h4 className="font-medium text-gray-900">{borrowing.bookTitle}</h4>
                    <p className="text-sm text-gray-600">by {borrowing.bookAuthor}</p>
                    <p className="text-xs text-gray-500">
                      Borrowed: {new Date(borrowing.borrowDate).toLocaleDateString()} •
                      Due: {new Date(borrowing.dueDate).toLocaleDateString()}
                    </p>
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
                    <span className="text-sm font-medium text-gray-900">
                      ${borrowing.fineAmount}
                    </span>
                  </div>
                </div>
              ))}
            </div>
          </CardContent>
        </Card>
      )}

      {/* Active Reservations */}
      {memberDashboard?.activeReservations && memberDashboard.activeReservations.length > 0 && (
        <Card>
          <CardHeader>
            <CardTitle>Active Reservations</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="space-y-4">
              {memberDashboard.activeReservations.map((reservation) => (
                <div key={reservation.reservationId} className="flex items-center justify-between p-4 bg-blue-50 rounded-lg">
                  <div className="flex-1">
                    <h4 className="font-medium text-gray-900">{reservation.bookTitle}</h4>
                    <p className="text-sm text-gray-600">by {reservation.bookAuthor}</p>
                    <p className="text-xs text-gray-500">
                      Reserved: {new Date(reservation.reservationDate).toLocaleDateString()} •
                      Expires: {new Date(reservation.expiryDate).toLocaleDateString()}
                    </p>
                  </div>
                  <div className="flex items-center space-x-4">
                    <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-blue-100 text-blue-800">
                      Queue position: {reservation.queuePosition}
                    </span>
                    <span className="text-sm font-medium text-gray-900">
                      {reservation.status}
                    </span>
                  </div>
                </div>
              ))}
            </div>
          </CardContent>
        </Card>
      )}

      {/* Quick Actions */}
      {memberDashboard?.quickActions && memberDashboard.quickActions.length > 0 && (
        <Card>
          <CardHeader>
            <CardTitle>Quick Actions</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
              {memberDashboard.quickActions.map((action) => (
                <button
                  key={action.name}
                  className={`p-4 rounded-lg border text-left transition-all ${action.isEnabled
                    ? 'border-gray-200 hover:border-gray-300 hover:shadow-md bg-white'
                    : 'border-gray-100 bg-gray-50 opacity-50 cursor-not-allowed'
                    }`}
                  disabled={!action.isEnabled}
                >
                  <div className="flex items-center justify-between">
                    <div>
                      <h4 className="font-medium text-gray-900">{action.name}</h4>
                      <p className="text-sm text-gray-600">{action.description}</p>
                    </div>
                    {action.badge && (
                      <span className="inline-flex items-center px-2 py-1 rounded-full text-xs font-medium bg-red-100 text-red-800">
                        {action.badge}
                      </span>
                    )}
                  </div>
                </button>
              ))}
            </div>
          </CardContent>
        </Card>
      )}

      {/* Recent Notifications */}
      {memberDashboard?.recentNotifications && memberDashboard.recentNotifications.length > 0 && (
        <Card>
          <CardHeader>
            <CardTitle>Recent Notifications</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="space-y-3">
              {memberDashboard.recentNotifications.map((notification) => (
                <div key={notification.id} className="flex items-start space-x-3 p-3 bg-gray-50 rounded-lg">
                  <div className="flex-1">
                    <p className="text-sm font-medium text-gray-900">{notification.title}</p>
                    <p className="text-sm text-gray-600">{notification.message}</p>
                    <p className="text-xs text-gray-500 mt-1">
                      {new Date(notification.createdAt).toLocaleDateString()}
                    </p>
                  </div>
                  {!notification.isRead && (
                    <div className="w-2 h-2 bg-blue-500 rounded-full"></div>
                  )}
                </div>
              ))}
            </div>
          </CardContent>
        </Card>
      )}
    </div>
  )
}

// Main Dashboard Component
export default function DashboardPage() {
  const { user } = useAuthStore()
  const isLibrarian = user?.userType === 'Librarian'

  return isLibrarian ? <LibrarianDashboard /> : <MemberDashboard />
}