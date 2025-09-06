import React, { useState } from 'react'
import { useQuery } from '@tanstack/react-query'
import { categoriesApi } from '@/services/api'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/Card'
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@/components/ui/Table'
import Button from '@/components/ui/Button'
import Input from '@/components/ui/Input'
import Badge from '@/components/ui/Badge'
import LoadingSpinner from '@/components/ui/LoadingSpinner'
import Modal from '@/components/ui/Modal'
import { PlusIcon, FolderIcon, FolderOpenIcon } from '@heroicons/react/24/outline'
import { Category } from '@/types'
import toast from 'react-hot-toast'
import { useAuthStore } from '@/stores/authStore'

export default function CategoriesPage() {
  const [showCreateModal, setShowCreateModal] = useState(false)
  const [editingCategory, setEditingCategory] = useState<Category | null>(null)
  const { user, token, isAuthenticated } = useAuthStore()

  const { data: categoriesData, isLoading, refetch, error } = useQuery({
    queryKey: ['categories'],
    queryFn: () => categoriesApi.getAll({ pageSize: 100 }),
  })


  // Form state
  const [name, setName] = useState('')
  const [description, setDescription] = useState('')
  const [parentCategoryId, setParentCategoryId] = useState<number | undefined>(undefined)
  const [isActive, setIsActive] = useState(true)
  const [isSubmitting, setIsSubmitting] = useState(false)

  const resetForm = () => {
    setName('')
    setDescription('')
    setParentCategoryId(undefined)
    setIsActive(true)
  }

  const openForCreate = () => {
    resetForm()
    setEditingCategory(null)
    setShowCreateModal(true)
  }

  const openForEdit = (category: Category) => {
    setEditingCategory(category)
    setName(category.name)
    setDescription(category.description || '')
    setParentCategoryId(category.parentCategoryId)
    setIsActive(category.isActive)
  }

  const handleSubmit = async () => {
    if (!name.trim()) {
      toast.error('Category name is required')
      return
    }
    setIsSubmitting(true)
    try {
      const payload: Partial<Category> = {
        name: name.trim(),
        description: description.trim() || undefined,
        parentCategoryId: parentCategoryId || undefined,
        isActive,
      }

      if (editingCategory) {
        await categoriesApi.update(editingCategory.id, payload)
        toast.success('Category updated')
      } else {
        await categoriesApi.create(payload)
        toast.success('Category created')
      }

      setShowCreateModal(false)
      setEditingCategory(null)
      resetForm()
      refetch()
    } catch (err: any) {
      toast.error(err?.response?.data?.message || 'Failed to save category')
    } finally {
      setIsSubmitting(false)
    }
  }

  const handleDelete = async (category: Category) => {
    if (!window.confirm(`Are you sure you want to delete "${category.name}"? This action cannot be undone.`)) {
      return
    }

    try {
      await categoriesApi.delete(category.id)
      toast.success('Category deleted successfully')
      refetch()
    } catch (err: any) {
      toast.error(err?.response?.data?.message || 'Failed to delete category')
    }
  }

  const handleAddSubcategory = (parentCategory: Category) => {
    resetForm()
    setEditingCategory(null)
    setParentCategoryId(parentCategory.id)
    setShowCreateModal(true)
  }

  if (isLoading) {
    return (
      <div className="flex items-center justify-center h-64">
        <LoadingSpinner size="lg" />
      </div>
    )
  }

  if (error) {
    return (
      <div className="flex items-center justify-center h-64">
        <div className="text-center">
          <h3 className="text-lg font-medium text-red-600">Error loading categories</h3>
          <p className="mt-2 text-sm text-gray-500">{error.message}</p>
          <button
            onClick={() => refetch()}
            className="mt-4 px-4 py-2 bg-blue-600 text-white rounded hover:bg-blue-700"
          >
            Retry
          </button>
        </div>
      </div>
    )
  }

  // Organize categories into tree structure
  const rootCategories = categoriesData?.items.filter(cat => !cat.parentCategoryId) || []
  const subCategories = categoriesData?.items.filter(cat => cat.parentCategoryId) || []

  const getCategoryWithChildren = (category: Category) => {
    const children = subCategories.filter(sub => sub.parentCategoryId === category.id)
    return { ...category, children }
  }

  return (
    <div className="space-y-6">
      <div className="flex justify-between items-center">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">Categories</h1>
          <p className="mt-1 text-sm text-gray-500">
            Organize your book collection with categories
          </p>
        </div>
        <Button onClick={openForCreate}>
          <PlusIcon className="h-4 w-4 mr-2" />
          Add Category
        </Button>
      </div>

      {/* Categories Tree */}
      <Card>
        <CardHeader>
          <CardTitle>Category Structure ({categoriesData?.totalCount || 0})</CardTitle>
        </CardHeader>
        <CardContent className="p-0">
          <Table>
            <TableHeader>
              <TableRow>
                <TableHead>Category</TableHead>
                <TableHead>Description</TableHead>
                <TableHead>Books Count</TableHead>
                <TableHead>Status</TableHead>
                <TableHead>Actions</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {rootCategories.map((category) => {
                const categoryWithChildren = getCategoryWithChildren(category)
                return (
                  <React.Fragment key={category.id}>
                    {/* Parent Category */}
                    <TableRow>
                      <TableCell>
                        <div className="flex items-center space-x-2">
                          <FolderIcon className="h-5 w-5 text-primary-600" />
                          <span className="font-medium text-gray-900">{category.name}</span>
                        </div>
                      </TableCell>
                      <TableCell>{category.description || 'N/A'}</TableCell>
                      <TableCell>
                        <Badge variant="info">{category.books?.length || 0}</Badge>
                      </TableCell>
                      <TableCell>
                        <Badge variant={category.isActive ? 'success' : 'default'}>
                          {category.isActive ? 'Active' : 'Inactive'}
                        </Badge>
                      </TableCell>
                      <TableCell>
                        <div className="flex space-x-2">
                          <Button
                            size="sm"
                            variant="outline"
                            onClick={() => openForEdit(category)}
                          >
                            Edit
                          </Button>
                          <Button
                            size="sm"
                            variant="ghost"
                            onClick={() => handleAddSubcategory(category)}
                          >
                            Add Subcategory
                          </Button>
                          <Button
                            size="sm"
                            variant="ghost"
                            onClick={() => handleDelete(category)}
                            className="text-red-600 hover:text-red-700 hover:bg-red-50"
                          >
                            Delete
                          </Button>
                        </div>
                      </TableCell>
                    </TableRow>

                    {/* Child Categories */}
                    {categoryWithChildren.children.map((child) => (
                      <TableRow key={child.id} className="bg-gray-50">
                        <TableCell>
                          <div className="flex items-center space-x-2 ml-6">
                            <FolderOpenIcon className="h-4 w-4 text-gray-400" />
                            <span className="text-gray-700">{child.name}</span>
                          </div>
                        </TableCell>
                        <TableCell>{child.description || 'N/A'}</TableCell>
                        <TableCell>
                          <Badge variant="info">{child.books?.length || 0}</Badge>
                        </TableCell>
                        <TableCell>
                          <Badge variant={child.isActive ? 'success' : 'default'}>
                            {child.isActive ? 'Active' : 'Inactive'}
                          </Badge>
                        </TableCell>
                        <TableCell>
                          <div className="flex space-x-2">
                            <Button
                              size="sm"
                              variant="outline"
                              onClick={() => openForEdit(child)}
                            >
                              Edit
                            </Button>
                            <Button
                              size="sm"
                              variant="ghost"
                              onClick={() => handleDelete(child)}
                              className="text-red-600 hover:text-red-700 hover:bg-red-50"
                            >
                              Delete
                            </Button>
                          </div>
                        </TableCell>
                      </TableRow>
                    ))}
                  </React.Fragment>
                )
              })}
            </TableBody>
          </Table>
        </CardContent>
      </Card>

      {/* Create/Edit Modal */}
      <Modal
        open={showCreateModal || !!editingCategory}
        onClose={() => {
          setShowCreateModal(false)
          setEditingCategory(null)
          setParentCategoryId(undefined)
        }}
        title={editingCategory ? 'Edit Category' : parentCategoryId ? 'Add Subcategory' : 'Add New Category'}
      >
        <div className="space-y-6">
          {parentCategoryId && !editingCategory && (
            <div className="p-3 bg-blue-50 border border-blue-200 rounded-md">
              <p className="text-sm text-blue-800">
                <strong>Parent Category:</strong> {rootCategories.find(c => c.id === parentCategoryId)?.name}
              </p>
            </div>
          )}

          <Input
            label="Category Name"
            placeholder="Enter category name"
            value={name}
            onChange={(e) => setName(e.target.value)}
          />

          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              Parent Category {editingCategory && editingCategory.parentCategoryId ? '(Subcategory)' : '(Optional)'}
            </label>
            <select
              className="input"
              value={parentCategoryId ?? ''}
              onChange={(e) =>
                setParentCategoryId(e.target.value ? Number(e.target.value) : undefined)
              }
              disabled={editingCategory && editingCategory.parentCategoryId !== undefined}
            >
              <option value="">No parent (Root category)</option>
              {rootCategories.map((category) => (
                <option key={category.id} value={category.id}>
                  {category.name}
                </option>
              ))}
            </select>
            {editingCategory && editingCategory.parentCategoryId && (
              <p className="mt-1 text-sm text-gray-500">
                This is a subcategory. Parent category cannot be changed.
              </p>
            )}
          </div>

          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              Description
            </label>
            <textarea
              className="input min-h-[80px]"
              placeholder="Enter category description"
              value={description}
              onChange={(e) => setDescription(e.target.value)}
            />
          </div>

          <div className="flex items-center">
            <input
              id="isActive"
              type="checkbox"
              className="h-4 w-4 rounded border-gray-300 text-primary-600 focus:ring-primary-600"
              checked={isActive}
              onChange={(e) => setIsActive(e.target.checked)}
            />
            <label htmlFor="isActive" className="ml-2 block text-sm text-gray-900">
              Active category
            </label>
          </div>

          <div className="flex justify-end space-x-3 pt-6 border-t">
            <Button
              variant="outline"
              onClick={() => {
                setShowCreateModal(false)
                setEditingCategory(null)
                setParentCategoryId(undefined)
                resetForm()
              }}
            >
              Cancel
            </Button>
            <Button onClick={handleSubmit} disabled={isSubmitting}>
              {isSubmitting
                ? 'Saving...'
                : editingCategory
                  ? 'Update Category'
                  : 'Create Category'}
            </Button>
          </div>
        </div>
      </Modal>
    </div>
  )
}