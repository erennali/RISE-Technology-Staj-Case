import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { memberApi } from '@/services/api'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/Card'
import LoadingSpinner from '@/components/ui/LoadingSpinner'
import {
    UserIcon,
    PencilIcon,
    CalendarIcon,
    IdentificationIcon,
    PhoneIcon,
    EnvelopeIcon,
    MapPinIcon,
} from '@heroicons/react/24/outline'
import { useState } from 'react'
import toast from 'react-hot-toast'

export default function MemberProfilePage() {
    const [isEditing, setIsEditing] = useState(false)
    const [formData, setFormData] = useState({
        firstName: '',
        lastName: '',
        phoneNumber: '',
        address: '',
    })

    const queryClient = useQueryClient()

    const { data: profile, isLoading } = useQuery({
        queryKey: ['member-profile'],
        queryFn: memberApi.getProfile,
    })

    const updateProfileMutation = useMutation({
        mutationFn: memberApi.updateProfile,
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['member-profile'] })
            queryClient.invalidateQueries({ queryKey: ['member-dashboard'] })
            setIsEditing(false)
            toast.success('Profile updated successfully!')
        },
        onError: () => {
            toast.error('Failed to update profile. Please try again.')
        },
    })

    if (isLoading) {
        return (
            <div className="flex items-center justify-center h-64">
                <LoadingSpinner size="lg" />
            </div>
        )
    }

    const handleEdit = () => {
        setFormData({
            firstName: profile?.firstName || '',
            lastName: profile?.lastName || '',
            phoneNumber: profile?.phoneNumber || '',
            address: profile?.address || '',
        })
        setIsEditing(true)
    }

    const handleCancel = () => {
        setIsEditing(false)
        setFormData({
            firstName: '',
            lastName: '',
            phoneNumber: '',
            address: '',
        })
    }

    const handleSave = () => {
        if (!formData.firstName.trim() || !formData.lastName.trim()) {
            toast.error('First name and last name are required.')
            return
        }

        updateProfileMutation.mutate(formData)
    }

    const handleInputChange = (field: string, value: string) => {
        setFormData(prev => ({ ...prev, [field]: value }))
    }

    return (
        <div className="space-y-6">
            <div className="flex items-center justify-between">
                <div>
                    <h1 className="text-2xl font-bold text-gray-900">My Profile</h1>
                    <p className="mt-1 text-sm text-gray-500">
                        Manage your account information and preferences.
                    </p>
                </div>
                {!isEditing && (
                    <button
                        onClick={handleEdit}
                        className="inline-flex items-center px-4 py-2 border border-gray-300 rounded-md shadow-sm text-sm font-medium text-gray-700 bg-white hover:bg-gray-50 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-blue-500"
                    >
                        <PencilIcon className="h-4 w-4 mr-2" />
                        Edit Profile
                    </button>
                )}
            </div>

            {/* Profile Header */}
            <Card>
                <CardContent className="p-6">
                    <div className="flex items-center space-x-6">
                        <div className="h-20 w-20 rounded-full bg-blue-600 flex items-center justify-center">
                            <UserIcon className="h-10 w-10 text-white" />
                        </div>
                        <div className="flex-1">
                            <h2 className="text-2xl font-bold text-gray-900">
                                {profile?.firstName} {profile?.lastName}
                            </h2>
                            <p className="text-gray-600">Membership #{profile?.membershipNumber}</p>
                            <div className="flex items-center space-x-4 mt-2">
                                <span className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium ${profile?.status === 'Active'
                                        ? 'bg-green-100 text-green-800'
                                        : 'bg-red-100 text-red-800'
                                    }`}>
                                    {profile?.status}
                                </span>
                                <span className="text-sm text-gray-600">
                                    {profile?.membershipType} Member
                                </span>
                            </div>
                        </div>
                    </div>
                </CardContent>
            </Card>

            {/* Membership Information */}
            <Card>
                <CardHeader>
                    <CardTitle>Membership Information</CardTitle>
                </CardHeader>
                <CardContent>
                    <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                        <div className="space-y-4">
                            <div>
                                <label className="block text-sm font-medium text-gray-700">Membership Number</label>
                                <div className="mt-1 flex items-center">
                                    <IdentificationIcon className="h-5 w-5 text-gray-400 mr-2" />
                                    <span className="text-gray-900">{profile?.membershipNumber}</span>
                                </div>
                            </div>

                            <div>
                                <label className="block text-sm font-medium text-gray-700">Membership Type</label>
                                <div className="mt-1">
                                    <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-blue-100 text-blue-800">
                                        {profile?.membershipType}
                                    </span>
                                </div>
                            </div>

                            <div>
                                <label className="block text-sm font-medium text-gray-700">Books Allowed</label>
                                <div className="mt-1">
                                    <span className="text-gray-900">{profile?.maxBooksAllowed} books</span>
                                </div>
                            </div>
                        </div>

                        <div className="space-y-4">
                            <div>
                                <label className="block text-sm font-medium text-gray-700">Member Since</label>
                                <div className="mt-1 flex items-center">
                                    <CalendarIcon className="h-5 w-5 text-gray-400 mr-2" />
                                    <span className="text-gray-900">
                                        {profile?.membershipStartDate ? new Date(profile.membershipStartDate).toLocaleDateString() : 'N/A'}
                                    </span>
                                </div>
                            </div>

                            <div>
                                <label className="block text-sm font-medium text-gray-700">Membership Expires</label>
                                <div className="mt-1 flex items-center">
                                    <CalendarIcon className="h-5 w-5 text-gray-400 mr-2" />
                                    <span className={`${profile?.membershipEndDate && new Date(profile.membershipEndDate) < new Date()
                                            ? 'text-red-600'
                                            : 'text-gray-900'
                                        }`}>
                                        {profile?.membershipEndDate ? new Date(profile.membershipEndDate).toLocaleDateString() : 'N/A'}
                                    </span>
                                    {profile?.membershipEndDate && new Date(profile.membershipEndDate) < new Date() && (
                                        <span className="ml-2 inline-flex items-center px-2 py-1 rounded-full text-xs font-medium bg-red-100 text-red-800">
                                            Expired
                                        </span>
                                    )}
                                </div>
                            </div>

                            <div>
                                <label className="block text-sm font-medium text-gray-700">Current Books</label>
                                <div className="mt-1">
                                    <span className="text-gray-900">{profile?.currentBooksCount} borrowed</span>
                                </div>
                            </div>
                        </div>
                    </div>
                </CardContent>
            </Card>

            {/* Personal Information */}
            <Card>
                <CardHeader>
                    <CardTitle>Personal Information</CardTitle>
                </CardHeader>
                <CardContent>
                    {isEditing ? (
                        <div className="space-y-6">
                            <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                                <div>
                                    <label className="block text-sm font-medium text-gray-700">First Name *</label>
                                    <input
                                        type="text"
                                        value={formData.firstName}
                                        onChange={(e) => handleInputChange('firstName', e.target.value)}
                                        className="mt-1 block w-full border-gray-300 rounded-md shadow-sm focus:ring-blue-500 focus:border-blue-500 sm:text-sm"
                                        required
                                    />
                                </div>

                                <div>
                                    <label className="block text-sm font-medium text-gray-700">Last Name *</label>
                                    <input
                                        type="text"
                                        value={formData.lastName}
                                        onChange={(e) => handleInputChange('lastName', e.target.value)}
                                        className="mt-1 block w-full border-gray-300 rounded-md shadow-sm focus:ring-blue-500 focus:border-blue-500 sm:text-sm"
                                        required
                                    />
                                </div>
                            </div>

                            <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                                <div>
                                    <label className="block text-sm font-medium text-gray-700">Phone Number</label>
                                    <input
                                        type="tel"
                                        value={formData.phoneNumber}
                                        onChange={(e) => handleInputChange('phoneNumber', e.target.value)}
                                        className="mt-1 block w-full border-gray-300 rounded-md shadow-sm focus:ring-blue-500 focus:border-blue-500 sm:text-sm"
                                    />
                                </div>

                                <div>
                                    <label className="block text-sm font-medium text-gray-700">Email</label>
                                    <div className="mt-1 flex items-center">
                                        <EnvelopeIcon className="h-5 w-5 text-gray-400 mr-2" />
                                        <span className="text-gray-900">{profile?.email}</span>
                                        <span className="ml-2 text-xs text-gray-500">(Cannot be changed)</span>
                                    </div>
                                </div>
                            </div>

                            <div>
                                <label className="block text-sm font-medium text-gray-700">Address</label>
                                <textarea
                                    value={formData.address}
                                    onChange={(e) => handleInputChange('address', e.target.value)}
                                    rows={3}
                                    className="mt-1 block w-full border-gray-300 rounded-md shadow-sm focus:ring-blue-500 focus:border-blue-500 sm:text-sm"
                                />
                            </div>

                            <div className="flex justify-end space-x-3">
                                <button
                                    onClick={handleCancel}
                                    className="px-4 py-2 border border-gray-300 rounded-md shadow-sm text-sm font-medium text-gray-700 bg-white hover:bg-gray-50 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-blue-500"
                                >
                                    Cancel
                                </button>
                                <button
                                    onClick={handleSave}
                                    disabled={updateProfileMutation.isPending}
                                    className="px-4 py-2 border border-transparent rounded-md shadow-sm text-sm font-medium text-white bg-blue-600 hover:bg-blue-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-blue-500 disabled:opacity-50"
                                >
                                    {updateProfileMutation.isPending ? 'Saving...' : 'Save Changes'}
                                </button>
                            </div>
                        </div>
                    ) : (
                        <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                            <div className="space-y-4">
                                <div>
                                    <label className="block text-sm font-medium text-gray-700">First Name</label>
                                    <div className="mt-1 flex items-center">
                                        <UserIcon className="h-5 w-5 text-gray-400 mr-2" />
                                        <span className="text-gray-900">{profile?.firstName}</span>
                                    </div>
                                </div>

                                <div>
                                    <label className="block text-sm font-medium text-gray-700">Last Name</label>
                                    <div className="mt-1 flex items-center">
                                        <UserIcon className="h-5 w-5 text-gray-400 mr-2" />
                                        <span className="text-gray-900">{profile?.lastName}</span>
                                    </div>
                                </div>

                                <div>
                                    <label className="block text-sm font-medium text-gray-700">Email</label>
                                    <div className="mt-1 flex items-center">
                                        <EnvelopeIcon className="h-5 w-5 text-gray-400 mr-2" />
                                        <span className="text-gray-900">{profile?.email}</span>
                                    </div>
                                </div>
                            </div>

                            <div className="space-y-4">
                                <div>
                                    <label className="block text-sm font-medium text-gray-700">Phone Number</label>
                                    <div className="mt-1 flex items-center">
                                        <PhoneIcon className="h-5 w-5 text-gray-400 mr-2" />
                                        <span className="text-gray-900">{profile?.phoneNumber || 'Not provided'}</span>
                                    </div>
                                </div>

                                <div>
                                    <label className="block text-sm font-medium text-gray-700">Address</label>
                                    <div className="mt-1 flex items-start">
                                        <MapPinIcon className="h-5 w-5 text-gray-400 mr-2 mt-0.5" />
                                        <span className="text-gray-900">{profile?.address || 'Not provided'}</span>
                                    </div>
                                </div>
                            </div>
                        </div>
                    )}
                </CardContent>
            </Card>

            {/* Account Statistics */}
            <Card>
                <CardHeader>
                    <CardTitle>Account Statistics</CardTitle>
                </CardHeader>
                <CardContent>
                    <div className="grid grid-cols-1 md:grid-cols-4 gap-6">
                        <div className="text-center">
                            <div className="text-2xl font-bold text-blue-600">{profile?.maxBooksAllowed}</div>
                            <div className="text-sm text-gray-600">Books Allowed</div>
                        </div>
                        <div className="text-center">
                            <div className="text-2xl font-bold text-green-600">{profile?.currentBooksCount}</div>
                            <div className="text-sm text-gray-600">Currently Borrowed</div>
                        </div>
                        <div className="text-center">
                            <div className={`text-2xl font-bold ${(profile?.totalFinesOwed || 0) > 0 ? 'text-red-600' : 'text-green-600'
                                }`}>
                                ${profile?.totalFinesOwed?.toFixed(2) || '0.00'}
                            </div>
                            <div className="text-sm text-gray-600">Outstanding Fines</div>
                        </div>
                        <div className="text-center">
                            <div className="text-2xl font-bold text-purple-600">{profile?.maxFineLimit}</div>
                            <div className="text-sm text-gray-600">Fine Limit</div>
                        </div>
                    </div>
                </CardContent>
            </Card>
        </div>
    )
}


