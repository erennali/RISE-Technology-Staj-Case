import { Fragment } from 'react'
import { Dialog, Transition } from '@headlessui/react'
import { Link, useLocation } from 'react-router-dom'
import { XMarkIcon } from '@heroicons/react/24/outline'
import {
  HomeIcon,
  BookOpenIcon,
  UsersIcon,
  ArrowsRightLeftIcon,
  CalendarDaysIcon,
  CurrencyDollarIcon,
  DocumentTextIcon,
  Cog6ToothIcon,
  BellIcon,
  MagnifyingGlassIcon,
  ChartBarIcon,
  ClipboardDocumentListIcon,
  UserGroupIcon,
  TagIcon,
  StarIcon,
  ExclamationTriangleIcon,
  ArrowUpTrayIcon,
} from '@heroicons/react/24/outline'
import { useAuthStore } from '@/stores/authStore'
import { useQuery } from '@tanstack/react-query'
import { memberApi } from '@/services/api'
import { clsx } from 'clsx'

const memberNavigation = [
  { name: 'Dashboard', href: '/dashboard', icon: HomeIcon },
  { name: 'Browse Books', href: '/books', icon: BookOpenIcon },
  { name: 'My Books', href: '/my-transactions', icon: ArrowsRightLeftIcon, badge: null },
  { name: 'Reservations', href: '/my-reservations', icon: CalendarDaysIcon, badge: null },
  { name: 'Fines & Payments', href: '/my-fines', icon: CurrencyDollarIcon, badge: null },
  { name: 'My Profile', href: '/profile', icon: UsersIcon },
  { name: 'Search', href: '/search', icon: MagnifyingGlassIcon },
  { name: 'Notifications', href: '/notifications', icon: BellIcon },
  { name: 'Settings', href: '/settings', icon: Cog6ToothIcon },
]

const librarianNavigation = [
  { name: 'Dashboard', href: '/dashboard', icon: HomeIcon },
  { name: 'Books', href: '/books', icon: BookOpenIcon },
  { name: 'Members', href: '/members', icon: UsersIcon },
  { name: 'Transactions', href: '/transactions', icon: ArrowsRightLeftIcon },
  { name: 'Reservations', href: '/reservations', icon: CalendarDaysIcon },
  { name: 'Fines', href: '/fines', icon: CurrencyDollarIcon },
  { name: 'Reports', href: '/reports', icon: DocumentTextIcon },
  { name: 'Notifications', href: '/notifications', icon: BellIcon },
  { name: 'Search', href: '/search', icon: MagnifyingGlassIcon },
  { name: 'Statistics', href: '/statistics', icon: ChartBarIcon },
  { name: 'Audit', href: '/audit', icon: ClipboardDocumentListIcon },
  { name: 'Librarians', href: '/librarians', icon: UserGroupIcon },
  { name: 'Categories', href: '/categories', icon: TagIcon },
  { name: 'Reviews', href: '/reviews', icon: StarIcon },
  { name: 'Alerts', href: '/alerts', icon: ExclamationTriangleIcon },
  { name: 'Import/Export', href: '/import-export', icon: ArrowUpTrayIcon },
  { name: 'Settings', href: '/settings', icon: Cog6ToothIcon },
]

interface SidebarProps {
  open: boolean
  setOpen: (open: boolean) => void
}

export default function Sidebar({ open, setOpen }: SidebarProps) {
  const location = useLocation()
  const { user, logout } = useAuthStore()

  // Fetch member dashboard data for dynamic badges
  const { data: memberDashboard } = useQuery({
    queryKey: ['member-dashboard-sidebar'],
    queryFn: memberApi.getDashboard,
    enabled: user?.userType === 'Member',
  })

  // Role-based navigation with dynamic badges
  let navigation = user?.userType === 'Librarian' ? librarianNavigation : memberNavigation

  if (user?.userType === 'Member' && memberDashboard) {
    navigation = memberNavigation.map(item => {
      let badge = null

      switch (item.href) {
        case '/my-transactions':
          const overdueCount = memberDashboard.currentBorrowings?.filter(b => b.isOverdue).length || 0
          if (overdueCount > 0) {
            badge = `${overdueCount} overdue`
          } else if (memberDashboard.currentBorrowings?.length > 0) {
            badge = `${memberDashboard.currentBorrowings.length} borrowed`
          }
          break
        case '/my-reservations':
          if (memberDashboard.activeReservations?.length > 0) {
            badge = `${memberDashboard.activeReservations.length} active`
          }
          break
        case '/my-fines':
          const pendingFines = memberDashboard.pendingFines?.length || 0
          if (pendingFines > 0) {
            badge = `$${memberDashboard.pendingFines?.reduce((sum, f) => sum + f.amount, 0).toFixed(0)} due`
          }
          break
        case '/notifications':
          const unreadCount = memberDashboard.recentNotifications?.filter(n => !n.isRead).length || 0
          if (unreadCount > 0) {
            badge = `${unreadCount} new`
          }
          break
      }

      return { ...item, badge }
    })
  }

  return (
    <>
      {/* Mobile sidebar */}
      <Transition.Root show={open} as={Fragment}>
        <Dialog as="div" className="relative z-50 lg:hidden" onClose={setOpen}>
          <Transition.Child
            as={Fragment}
            enter="transition-opacity ease-linear duration-300"
            enterFrom="opacity-0"
            enterTo="opacity-100"
            leave="transition-opacity ease-linear duration-300"
            leaveFrom="opacity-100"
            leaveTo="opacity-0"
          >
            <div className="fixed inset-0 bg-gray-900/80" />
          </Transition.Child>

          <div className="fixed inset-0 flex">
            <Transition.Child
              as={Fragment}
              enter="transition ease-in-out duration-300 transform"
              enterFrom="-translate-x-full"
              enterTo="translate-x-0"
              leave="transition ease-in-out duration-300 transform"
              leaveFrom="translate-x-0"
              leaveTo="-translate-x-full"
            >
              <Dialog.Panel className="relative mr-16 flex w-full max-w-xs flex-1">
                <Transition.Child
                  as={Fragment}
                  enter="ease-in-out duration-300"
                  enterFrom="opacity-0"
                  enterTo="opacity-100"
                  leave="ease-in-out duration-300"
                  leaveFrom="opacity-100"
                  leaveTo="opacity-0"
                >
                  <div className="absolute left-full top-0 flex w-16 justify-center pt-5">
                    <button type="button" className="-m-2.5 p-2.5" onClick={() => setOpen(false)}>
                      <span className="sr-only">Close sidebar</span>
                      <XMarkIcon className="h-6 w-6 text-white" aria-hidden="true" />
                    </button>
                  </div>
                </Transition.Child>
                <div className="flex grow flex-col gap-y-5 overflow-y-auto bg-white px-6 pb-4">
                  <div className="flex h-16 shrink-0 items-center">
                    <img
                      className="h-8 w-auto"
                      src="/library-icon.svg"
                      alt="RISE Library"
                    />
                    <span className="ml-3 text-xl font-semibold text-gray-900">RISE Library</span>
                  </div>
                  <nav className="flex flex-1 flex-col">
                    <ul role="list" className="flex flex-1 flex-col gap-y-7">
                      <li>
                        <ul role="list" className="-mx-2 space-y-1">
                          {navigation.map((item) => (
                            <li key={item.name}>
                              <Link
                                to={item.href}
                                className={clsx(
                                  location.pathname === item.href
                                    ? 'bg-primary-50 text-primary-600'
                                    : 'text-gray-700 hover:text-primary-600 hover:bg-gray-50',
                                  'group flex gap-x-3 rounded-md p-2 text-sm leading-6 font-medium'
                                )}
                                onClick={() => setOpen(false)}
                              >
                                <item.icon
                                  className={clsx(
                                    location.pathname === item.href ? 'text-primary-600' : 'text-gray-400 group-hover:text-primary-600',
                                    'h-6 w-6 shrink-0'
                                  )}
                                  aria-hidden="true"
                                />
                                <span className="flex-1">{item.name}</span>
                                {item.badge && (
                                  <span className={clsx(
                                    'inline-flex items-center px-2 py-0.5 rounded-full text-xs font-medium',
                                    location.pathname === item.href
                                      ? 'bg-primary-100 text-primary-700'
                                      : 'bg-red-100 text-red-700'
                                  )}>
                                    {item.badge}
                                  </span>
                                )}
                              </Link>
                            </li>
                          ))}
                        </ul>
                      </li>
                    </ul>
                  </nav>
                </div>
              </Dialog.Panel>
            </Transition.Child>
          </div>
        </Dialog>
      </Transition.Root>

      {/* Static sidebar for desktop */}
      <div className="hidden lg:fixed lg:inset-y-0 lg:z-50 lg:flex lg:w-72 lg:flex-col">
        <div className="flex grow flex-col gap-y-5 overflow-y-auto border-r border-gray-200 bg-white px-6 pb-4">
          <div className="flex h-16 shrink-0 items-center">
            <img
              className="h-8 w-auto"
              src="/library-icon.svg"
              alt="RISE Library"
            />
            <span className="ml-3 text-xl font-semibold text-gray-900">RISE Library</span>
          </div>
          <nav className="flex flex-1 flex-col">
            <ul role="list" className="flex flex-1 flex-col gap-y-7">
              <li>
                <ul role="list" className="-mx-2 space-y-1">
                  {navigation.map((item) => (
                    <li key={item.name}>
                      <Link
                        to={item.href}
                        className={clsx(
                          location.pathname === item.href
                            ? 'bg-primary-50 text-primary-600'
                            : 'text-gray-700 hover:text-primary-600 hover:bg-gray-50',
                          'group flex gap-x-3 rounded-md p-2 text-sm leading-6 font-medium transition-colors'
                        )}
                      >
                        <item.icon
                          className={clsx(
                            location.pathname === item.href ? 'text-primary-600' : 'text-gray-400 group-hover:text-primary-600',
                            'h-6 w-6 shrink-0 transition-colors'
                          )}
                          aria-hidden="true"
                        />
                        <span className="flex-1">{item.name}</span>
                        {item.badge && (
                          <span className={clsx(
                            'inline-flex items-center px-2 py-0.5 rounded-full text-xs font-medium',
                            location.pathname === item.href
                              ? 'bg-primary-100 text-primary-700'
                              : 'bg-red-100 text-red-700'
                          )}>
                            {item.badge}
                          </span>
                        )}
                      </Link>
                    </li>
                  ))}
                </ul>
              </li>
              <li className="mt-auto">
                <div className="flex items-center gap-x-4 px-2 py-3 text-sm font-medium leading-6 text-gray-900">
                  <div className="h-8 w-8 rounded-full bg-primary-600 flex items-center justify-center">
                    <span className="text-sm font-medium text-white">
                      {user?.firstName?.[0]}{user?.lastName?.[0]}
                    </span>
                  </div>
                  <div className="flex-1">
                    <p className="text-sm font-medium text-gray-900">
                      {user?.firstName} {user?.lastName}
                    </p>
                    <p className="text-xs text-gray-500">{user?.userType}</p>
                  </div>
                </div>
                <button
                  onClick={logout}
                  className="w-full text-left px-2 py-2 text-sm text-gray-700 hover:bg-gray-50 rounded-md transition-colors"
                >
                  Sign out
                </button>
              </li>
            </ul>
          </nav>
        </div>
      </div>
    </>
  )
}