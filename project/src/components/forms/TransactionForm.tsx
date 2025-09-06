import { useState, useEffect } from 'react'
import { useQuery } from '@tanstack/react-query'
import { membersApi, booksApi } from '@/services/api'
import { Member } from '@/types'
import Button from '@/components/ui/Button'
import Input from '@/components/ui/Input'
import Modal from '@/components/ui/Modal'

interface TransactionFormProps {
    isOpen: boolean
    onClose: () => void
    onSave: (data: TransactionFormData) => void
}

export interface TransactionFormData {
    memberId: number
    bookId: number
    days: number
    notes?: string
}

export default function TransactionForm({ isOpen, onClose, onSave }: TransactionFormProps) {
    const [formData, setFormData] = useState<TransactionFormData>({
        memberId: 0,
        bookId: 0,
        days: 14,
        notes: '',
    })
    const [selectedMember, setSelectedMember] = useState<Member | null>(null)
    const [selectedBook, setSelectedBook] = useState<any>(null)

    // Fetch members and books for selection
    const { data: membersData } = useQuery({
        queryKey: ['members-list'],
        queryFn: () => membersApi.getAll({ pageSize: 100 }),
        enabled: isOpen,
    })

    const { data: booksData } = useQuery({
        queryKey: ['books-available'],
        queryFn: () => booksApi.getAll({ status: 'Available', pageSize: 100 }),
        enabled: isOpen,
    })

    useEffect(() => {
        if (!isOpen) {
            setFormData({
                memberId: 0,
                bookId: 0,
                days: 14,
                notes: '',
            })
            setSelectedMember(null)
            setSelectedBook(null)
        }
    }, [isOpen])

    const handleSubmit = (e: React.FormEvent) => {
        e.preventDefault()
        if (formData.memberId && formData.bookId) {
            onSave(formData)
        }
    }

    const handleMemberChange = (memberId: number) => {
        const member = membersData?.items.find(m => m.id === memberId)
        setSelectedMember(member || null)
        setFormData(prev => ({ ...prev, memberId }))
    }

    const handleBookChange = (bookId: number) => {
        const book = booksData?.items.find(b => b.id === bookId)
        setSelectedBook(book || null)
        setFormData(prev => ({ ...prev, bookId }))
    }

    return (
        <Modal
            open={isOpen}
            onClose={onClose}
            title="New Book Transaction"
            size="lg"
        >
            <form onSubmit={handleSubmit} className="space-y-6">
                {/* Member Selection */}
                <div>
                    <label className="block text-sm font-medium text-gray-700 mb-2">
                        Select Member *
                    </label>
                    <select
                        value={formData.memberId}
                        onChange={(e) => handleMemberChange(Number(e.target.value))}
                        className="input w-full"
                        required
                    >
                        <option value="">Choose a member...</option>
                        {membersData?.items.map((member) => (
                            <option key={member.id} value={member.id}>
                                {member.firstName} {member.lastName} - {member.membershipNumber}
                            </option>
                        ))}
                    </select>
                    {selectedMember && (
                        <div className="mt-2 p-3 bg-gray-50 rounded-md">
                            <div className="text-sm">
                                <p><strong>Membership:</strong> {selectedMember.membershipType}</p>
                                <p><strong>Books Allowed:</strong> {selectedMember.maxBooksAllowed}</p>
                                <p><strong>Currently Borrowed:</strong> {selectedMember.currentBooksCount}</p>
                                {selectedMember.totalFinesOwed > 0 && (
                                    <p className="text-red-600">
                                        <strong>Outstanding Fines:</strong> ${selectedMember.totalFinesOwed}
                                    </p>
                                )}
                            </div>
                        </div>
                    )}
                </div>

                {/* Book Selection */}
                <div>
                    <label className="block text-sm font-medium text-gray-700 mb-2">
                        Select Book *
                    </label>
                    <select
                        value={formData.bookId}
                        onChange={(e) => handleBookChange(Number(e.target.value))}
                        className="input w-full"
                        required
                    >
                        <option value="">Choose a book...</option>
                        {booksData?.items.map((book) => (
                            <option key={book.id} value={book.id}>
                                {book.title} by {book.author}
                            </option>
                        ))}
                    </select>
                    {selectedBook && (
                        <div className="mt-2 p-3 bg-gray-50 rounded-md">
                            <div className="text-sm">
                                <p><strong>ISBN:</strong> {selectedBook.isbn}</p>
                                <p><strong>Category:</strong> {selectedBook.category?.name}</p>
                                <p><strong>Available Copies:</strong> {selectedBook.availableCopies}/{selectedBook.totalCopies}</p>
                            </div>
                        </div>
                    )}
                </div>

                {/* Loan Duration */}
                <div>
                    <label className="block text-sm font-medium text-gray-700 mb-2">
                        Loan Duration (Days)
                    </label>
                    <Input
                        type="number"
                        value={formData.days}
                        onChange={(e) => setFormData(prev => ({ ...prev, days: Number(e.target.value) }))}
                        min="1"
                        max="90"
                        className="w-full"
                    />
                    <p className="mt-1 text-xs text-gray-500">
                        Due date will be calculated as today + {formData.days} days
                    </p>
                </div>

                {/* Notes */}
                <div>
                    <label className="block text-sm font-medium text-gray-700 mb-2">
                        Notes (Optional)
                    </label>
                    <textarea
                        value={formData.notes}
                        onChange={(e) => setFormData(prev => ({ ...prev, notes: e.target.value }))}
                        rows={3}
                        className="input w-full"
                        placeholder="Any additional notes about this transaction..."
                    />
                </div>

                {/* Form Actions */}
                <div className="flex justify-end space-x-3 pt-4 border-t">
                    <Button
                        type="button"
                        variant="outline"
                        onClick={onClose}
                    >
                        Cancel
                    </Button>
                    <Button
                        type="submit"
                        disabled={!formData.memberId || !formData.bookId}
                    >
                        Create Transaction
                    </Button>
                </div>
            </form>
        </Modal>
    )
}


