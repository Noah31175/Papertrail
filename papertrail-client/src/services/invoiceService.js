const STORAGE_KEY = 'papertrail-invoices'

const sampleInvoices = [
    {
        id: 1,
        invoiceNumber: 'INV-1001',
        clientId: 1,
        projectId: 1,
        issueDate: '2026-11-01',
        dueDate: '2026-11-28',
        status: 'Unpaid',
        items: [
            {
                description: 'Website Redesign',
                quantity: 1,
                unitPrice: 480,
            },
        ],
        total: 480,
    },
    {
        id: 2,
        invoiceNumber: 'INV-1002',
        clientId: 2,
        projectId: 2,
        issueDate: '2026-10-20',
        dueDate: '2026-11-15',
        status: 'Paid',
        items: [
            {
                description: 'Logo Design',
                quantity: 1,
                unitPrice: 650,
            },
        ],
        total: 650,
    },
    {
        id: 3,
        invoiceNumber: 'INV-1003',
        clientId: 3,
        projectId: 3,
        issueDate: '2026-11-20',
        dueDate: '2026-12-10',
        status: 'Draft',
        items: [
            {
                description: 'Mobile App Design',
                quantity: 1,
                unitPrice: 800,
            },
        ],
        total: 800,
    },
    {
        id: 4,
        invoiceNumber: 'INV-1004',
        clientId: 4,
        projectId: 4,
        issueDate: '2026-10-01',
        dueDate: '2026-11-10',
        status: 'Overdue',
        items: [
            {
                description: 'SEO Optimization',
                quantity: 2,
                unitPrice: 150,
            },
        ],
        total: 300,
    },
]

export function calculateInvoiceTotal(items) {
    return Number(
        items.reduce((total, item) => {
            return total + Number(item.quantity || 0) * Number(item.unitPrice || 0)
        }, 0).toFixed(2)
    )
}

export function getInvoices() {
    const savedInvoices = localStorage.getItem(STORAGE_KEY)

    if (savedInvoices) {
        try {
            const invoices = JSON.parse(savedInvoices)

            if (Array.isArray(invoices)) {
                return invoices
            }
        } catch (error) {
            console.error('Could not load invoices:', error)
        }
    }

    localStorage.setItem(STORAGE_KEY, JSON.stringify(sampleInvoices))

    return [...sampleInvoices]
}

export function getInvoiceById(id) {
    const invoices = getInvoices()

    return invoices.find(
        invoice => String(invoice.id) === String(id)
    )
}

export function saveInvoice(invoice) {
    const invoices = getInvoices()

    const updatedInvoice = {
        ...invoice,
        clientId: Number(invoice.clientId),
        projectId: invoice.projectId ? Number(invoice.projectId) : null,
        items: Array.isArray(invoice.items) ? invoice.items : [],
    }

    updatedInvoice.total = calculateInvoiceTotal(updatedInvoice.items)

    if (invoice.id !== undefined && invoice.id !== null) {
        const index = invoices.findIndex(
            existingInvoice => String(existingInvoice.id) === String(invoice.id)
        )

        if (index !== -1) {
            invoices[index] = {
                ...invoices[index],
                ...updatedInvoice,
            }

            localStorage.setItem(STORAGE_KEY, JSON.stringify(invoices))

            return invoices[index]
        }
    }

    const newId = invoices.length > 0
        ? Math.max(...invoices.map(invoice => Number(invoice.id) || 0)) + 1
        : 1

    const newInvoice = {
        ...updatedInvoice,
        id: newId,
        invoiceNumber: `INV-${1000 + newId}`,
        status: invoice.status || 'Draft',
    }

    invoices.push(newInvoice)

    localStorage.setItem(STORAGE_KEY, JSON.stringify(invoices))

    return newInvoice
}

export function deleteInvoice(id) {
    const invoices = getInvoices()

    const updatedInvoices = invoices.filter(
        invoice => String(invoice.id) !== String(id)
    )

    localStorage.setItem(STORAGE_KEY, JSON.stringify(updatedInvoices))
}