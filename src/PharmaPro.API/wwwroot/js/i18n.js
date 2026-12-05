/**
 * PharmaPro front-end localization.
 *
 * The selected language is stored in localStorage under `pharmapro_lang`.
 * English is the default and is also the fallback for any missing key.
 */

const STORAGE_KEY = 'pharmapro_lang';
const SUPPORTED_LANGUAGES = ['en', 'ar'];
const DEFAULT_LANGUAGE = 'en';

const translations = {
  en: {
    'common.brand': 'PharmaPro',
    'common.appSubtitle': 'PharmaPro Sales & Inventory Control Center',
    'common.currency': 'EGP',
    'common.egp': 'EGP',
    'common.save': 'Save',
    'common.cancel': 'Cancel',
    'common.close': 'Close',
    'common.edit': 'Edit',
    'common.deactivate': 'Deactivate',
    'common.active': 'Active',
    'common.inactive': 'Inactive',
    'common.actions': 'Actions',
    'common.status': 'Status',
    'common.previous': 'Previous',
    'common.next': 'Next',
    'common.search': 'Search',
    'common.add': 'Add',
    'common.print': 'Print',
    'common.processing': 'Processing...',
    'common.loading': 'Loading...',
    'common.optional': 'Optional',
    'common.required': 'Required',
    'common.menu': 'Menu',
    'common.language': 'Language',
    'common.switchToArabic': 'Switch to Arabic',
    'common.switchToEnglish': 'Switch to English',
    'common.pageOf': 'Page {page} of {total}',
    'common.pageOfCount': 'Page {page} of {total} ({count} medicines)',
    'common.units': 'units',
    'common.unit': 'unit',
    'common.unitsCount': '{count} units',
    'common.items': 'items',
    'common.item': 'item',
    'common.daysShort': 'd',
    'common.batchLabel': 'Batch:',
    'common.notAvailable': '—',
    'common.arrow': '→',

    'role.Admin': 'Admin',
    'role.SalesClerk': 'Sales Clerk',
    'role.StockManager': 'Stock Manager',

    'nav.overview': 'Overview',
    'nav.dashboard': 'Dashboard',
    'nav.pointOfSale': 'Point of Sale',
    'nav.pos': 'POS Terminal',
    'nav.sales': 'Sales History',
    'nav.catalogStock': 'Catalog & Stock',
    'nav.products': 'Products & Categories',
    'nav.inventory': 'Inventory & Batches',
    'nav.stockIn': 'Stock-In Deliveries',
    'nav.suppliers': 'Suppliers',
    'nav.movements': 'Movement Log',
    'nav.administration': 'Administration',
    'nav.users': 'User Management',
    'nav.signOut': 'Sign Out',
    'nav.brandSub': 'Sales & Inventory',

    'page.login.title': 'Sign In — PharmaPro',
    'page.dashboard.title': 'Dashboard — PharmaPro',
    'page.products.title': 'Catalog — PharmaPro',
    'page.suppliers.title': 'Suppliers — PharmaPro',
    'page.stockIn.title': 'Stock-In Deliveries — PharmaPro',
    'page.inventory.title': 'Inventory & Batches — PharmaPro',
    'page.movements.title': 'Movement Log — PharmaPro',
    'page.pos.title': 'POS Terminal — PharmaPro',
    'page.sales.title': 'Sales History — PharmaPro',
    'page.users.title': 'User Management — PharmaPro',

    'login.email': 'Email Address',
    'login.password': 'Password',
    'login.signIn': 'Sign In',
    'login.signingIn': 'Signing in...',
    'login.quickDemo': 'Quick Demo Autofill',
    'login.demoAdmin': 'Admin',
    'login.demoSalesClerk': 'Sales Clerk',
    'login.demoStockManager': 'Stock Manager',

    'dashboard.pageTitle': 'Dashboard & Analytics',
    'dashboard.trend7': 'Sales Trend: Last 7 Days',
    'dashboard.trend30': 'Sales Trend: Last 30 Days',
    'dashboard.expiry15': 'Expiry Window: 15 Days',
    'dashboard.expiry30': 'Expiry Window: 30 Days',
    'dashboard.expiry60': 'Expiry Window: 60 Days',
    'dashboard.openPos': 'Open POS Terminal',
    'dashboard.recordStockIn': 'Record Stock-In',
    'dashboard.activeMedicines': 'Active Medicines',
    'dashboard.activeUnitsAtCost': '{units} active units • {value} at cost',
    'dashboard.lowStockAlerts': 'Low-Stock Alerts',
    'dashboard.atOrBelowReorder': 'At or below reorder level',
    'dashboard.nearExpiryBatches': 'Near-Expiry Batches',
    'dashboard.expiredBatchWithStock': '{count} expired batch with stock',
    'dashboard.expiredBatchesWithStock': '{count} expired batches with stock',
    'dashboard.noExpiredStock': 'No expired stock on shelf',
    'dashboard.todaysSales': "Today's Sales",
    'dashboard.todaySalesSummary': 'Today: {today} • All-time: {total} ({revenue})',
    'dashboard.dailyTrend': 'Daily Completed Sales Trend',
    'dashboard.topSelling': 'Top-Selling Medicines',
    'dashboard.restock': 'Restock',
    'dashboard.viewBatches': 'View Batches',
    'dashboard.medicine': 'Medicine',
    'dashboard.available': 'Available',
    'dashboard.reorderAt': 'Reorder At',
    'dashboard.medicineBatch': 'Medicine / Batch',
    'dashboard.expiry': 'Expiry',
    'dashboard.remaining': 'Remaining',
    'dashboard.noSalesData': 'No sales data in this period.',
    'dashboard.noCompletedSalesWindow': 'No completed sales in this window yet.',
    'dashboard.noCompletedSalesPeriod': 'No completed sales in this period yet.',
    'dashboard.revenueSummary': 'revenue • {count} completed sale',
    'dashboard.revenueSummaryPlural': 'revenue • {count} completed sales',
    'dashboard.revenuePerDay': 'Revenue (EGP) per day',
    'dashboard.chartAria': 'Daily completed sales revenue chart',
    'dashboard.sold': '{count} sold',
    'dashboard.saleCount': '{count} sale',
    'dashboard.saleCountPlural': '{count} sales',
    'dashboard.noLowStock': 'All products are above reorder level.',
    'dashboard.noExpiringBatches': 'No batches expiring in this window.',
    'dashboard.batchNumber': 'Batch: {batch}',

    'products.pageTitle': 'Products & Categories',
    'products.searchPlaceholder': 'Search name, SKU, barcode...',
    'products.allCategories': 'All Categories',
    'products.allStockStatuses': 'All Stock Statuses',
    'products.categories': 'Categories',
    'products.addMedicine': '+ Add Medicine',
    'products.addMedicineTitle': 'Add Medicine',
    'products.editMedicineTitle': 'Edit Medicine',
    'products.noMedicines': 'No medicines match your filters.',
    'products.sku': 'SKU *',
    'products.skuLabel': 'SKU: {sku}',
    'products.medicineName': 'Medicine Name *',
    'products.barcode': 'Barcode',
    'products.sellingPrice': 'Selling Price (EGP) *',
    'products.reorderLevel': 'Reorder Level *',
    'products.category': 'Category *',
    'products.imageUrl': 'Image URL',
    'products.saveMedicine': 'Save Medicine',
    'products.hide': 'Hide',
    'products.manageCategories': 'Manage Categories',
    'products.newCategoryName': 'New category name',
    'products.description': 'Description',
    'products.categoryItems': '{count} items',
    'products.deactivateConfirm': 'Deactivate this medicine? Historical sales remain intact.',
    'products.medicineDeactivated': 'Medicine deactivated.',
    'products.categoryDeactivated': 'Category deactivated.',
    'products.medicineUpdated': 'Medicine updated.',
    'products.medicineAdded': 'Medicine added.',
    'products.categoryAdded': 'Category added.',

    'suppliers.pageTitle': 'Suppliers Directory',
    'suppliers.searchPlaceholder': 'Search supplier name, phone, email...',
    'suppliers.addSupplier': '+ Add Supplier',
    'suppliers.addSupplierTitle': 'Add Supplier',
    'suppliers.editSupplierTitle': 'Edit Supplier',
    'suppliers.supplier': 'Supplier',
    'suppliers.contactPerson': 'Contact Person',
    'suppliers.phone': 'Phone',
    'suppliers.email': 'Email',
    'suppliers.deliveries': 'Deliveries',
    'suppliers.status': 'Status',
    'suppliers.actions': 'Actions',
    'suppliers.noSuppliers': 'No suppliers found.',
    'suppliers.companyName': 'Company Name *',
    'suppliers.address': 'Address',
    'suppliers.saveSupplier': 'Save Supplier',
    'suppliers.deactivateConfirm': 'Deactivate this supplier?',
    'suppliers.supplierDeactivated': 'Supplier deactivated.',
    'suppliers.supplierUpdated': 'Supplier updated.',
    'suppliers.supplierAdded': 'Supplier added.',

    'stockIn.pageTitle': 'Stock-In Deliveries',
    'stockIn.recordNew': 'Record New Stock-In Delivery',
    'stockIn.addBatchRow': '+ Add Batch Row',
    'stockIn.supplier': 'Supplier *',
    'stockIn.referencePo': 'Reference / PO Number',
    'stockIn.referencePlaceholder': 'e.g., PO-2026-105',
    'stockIn.notes': 'Notes',
    'stockIn.notesPlaceholder': 'Optional delivery notes',
    'stockIn.medicine': 'Medicine *',
    'stockIn.batchNumber': 'Batch # *',
    'stockIn.batchPlaceholder': 'B-001',
    'stockIn.expiryDate': 'Expiry Date *',
    'stockIn.qty': 'Qty *',
    'stockIn.unitCost': 'Unit Cost (EGP) *',
    'stockIn.lineTotal': 'Line Total',
    'stockIn.totalDeliveryCost': 'Total Delivery Cost:',
    'stockIn.confirm': 'Confirm Stock-In',
    'stockIn.pastDeliveries': 'Past Stock-In Deliveries',
    'stockIn.id': 'ID',
    'stockIn.date': 'Date',
    'stockIn.supplierColumn': 'Supplier',
    'stockIn.reference': 'Reference',
    'stockIn.recordedBy': 'Recorded By',
    'stockIn.batches': 'Batches',
    'stockIn.totalCost': 'Total Cost',
    'stockIn.noDeliveries': 'No deliveries yet.',
    'stockIn.recorded': 'Stock-in delivery recorded!',
    'stockIn.removeRow': 'Remove row',

    'inventory.pageTitle': 'Inventory & Batches (FEFO)',
    'inventory.allProducts': 'All Products',
    'inventory.allBatchStatuses': 'All Batch Statuses (FEFO Order)',
    'inventory.statusActive': 'OK (Active)',
    'inventory.receiveStockIn': '+ Receive Stock-In',
    'inventory.batchNumber': 'Batch #',
    'inventory.medicine': 'Medicine',
    'inventory.supplier': 'Supplier',
    'inventory.expiryDate': 'Expiry Date',
    'inventory.remainingReceived': 'Remaining / Received',
    'inventory.unitCost': 'Unit Cost',
    'inventory.status': 'Status',
    'inventory.action': 'Action',
    'inventory.noBatches': 'No batches found.',
    'inventory.adjust': 'Adjust',
    'inventory.adjustTitle': 'Adjust Batch Stock',
    'inventory.quantityDelta': 'Quantity Delta (e.g. -5 for damaged, +5 for recount) *',
    'inventory.reason': 'Reason (Mandatory) *',
    'inventory.reasonPlaceholder': 'e.g., Damaged during handling',
    'inventory.applyAdjustment': 'Apply Adjustment',
    'inventory.batchInfo': 'Batch {batch} (Current remaining: {remaining})',
    'inventory.adjusted': 'Batch stock adjusted.',

    'movements.pageTitle': 'Stock Movement Audit Log',
    'movements.allProducts': 'All Products',
    'movements.allTypes': 'All Movement Types',
    'movements.timestamp': 'Timestamp',
    'movements.type': 'Type',
    'movements.medicine': 'Medicine',
    'movements.batchNumber': 'Batch #',
    'movements.delta': 'Delta',
    'movements.after': 'After',
    'movements.referenceReason': 'Reference / Reason',
    'movements.user': 'User',
    'movements.noMovements': 'No stock movements match filters.',

    'pos.pageTitle': 'POS Terminal',
    'pos.scanPlaceholder': 'Scan barcode (press Enter) or search medicine name / SKU...',
    'pos.currentCart': 'Current Sale Cart',
    'pos.clear': 'Clear',
    'pos.emptyCart': 'Click a medicine or scan a barcode to add items.',
    'pos.paymentMethod': 'Payment Method',
    'pos.cash': 'Cash',
    'pos.card': 'Card',
    'pos.insurance': 'Insurance',
    'pos.discount': 'Discount (EGP)',
    'pos.total': 'Total',
    'pos.confirmSale': 'Confirm & Complete Sale',
    'pos.processing': 'Processing...',
    'pos.receiptTitle': 'Sale Receipt',
    'pos.close': 'Close',
    'pos.printReceipt': 'Print Receipt',
    'pos.noMatchingMedicines': 'No matching active medicines.',
    'pos.add': '+ Add',
    'pos.onlyUnitsAvailable': 'Only {count} non-expired units available for {name}.',
    'pos.maxAvailableStock': 'Max available stock is {count}.',
    'pos.saleCompleted': 'Sale completed!',
    'pos.receiptPharmacy': 'PharmaPro Pharmacy',
    'pos.cashier': 'Cashier: {name}',
    'pos.item': 'Item',
    'pos.qty': 'Qty',
    'pos.price': 'Price',
    'pos.subtotal': 'Subtotal',
    'pos.fefo': 'FEFO: {batches}',
    'pos.discountLine': 'Discount: -{amount}',
    'pos.totalPaid': 'Total Paid: {amount}',

    'sales.pageTitle': 'Sales History & Receipts',
    'sales.allStatuses': 'All Statuses',
    'sales.completed': 'Completed',
    'sales.voided': 'Voided',
    'sales.newSale': '+ New POS Sale',
    'sales.saleNumber': 'Sale #',
    'sales.date': 'Date',
    'sales.cashier': 'Cashier',
    'sales.payment': 'Payment',
    'sales.items': 'Items',
    'sales.total': 'Total',
    'sales.status': 'Status',
    'sales.actions': 'Actions',
    'sales.noSales': 'No sales found.',
    'sales.receipt': 'Receipt',
    'sales.receiptTitle': 'Sale Receipt',
    'sales.voidSale': 'Void Sale',
    'sales.close': 'Close',
    'sales.print': 'Print',
    'sales.voidWarning': 'Voiding this sale will restore all deducted quantities back to their original batches.',
    'sales.voidReason': 'Void Reason *',
    'sales.voidReasonPlaceholder': 'e.g., Customer returned unopened package',
    'sales.confirmVoid': 'Confirm Void',
    'sales.voidedBy': 'Voided by {name} on {date} — Reason: {reason}',
    'sales.medicine': 'Medicine',
    'sales.qty': 'Qty',
    'sales.unitPrice': 'Unit Price',
    'sales.fefoBreakdown': 'FEFO Batch Breakdown',
    'sales.subtotal': 'Subtotal',
    'sales.discountLine': 'Discount: -{amount}',
    'sales.totalLine': 'Total: {amount}',
    'sales.voidedSuccess': 'Sale voided and stock restored.',

    'users.pageTitle': 'User Management',
    'users.searchPlaceholder': 'Search name or email...',
    'users.allRoles': 'All Roles',
    'users.allStatuses': 'All Statuses',
    'users.createUser': '+ Create User',
    'users.createUserTitle': 'Create User',
    'users.editUserTitle': 'Edit User',
    'users.fullName': 'Full Name *',
    'users.email': 'Email *',
    'users.password': 'Password *',
    'users.role': 'Role *',
    'users.fullNameHeader': 'Full Name',
    'users.emailHeader': 'Email',
    'users.roleHeader': 'Role',
    'users.created': 'Created',
    'users.saveUser': 'Save User',
    'users.noUsers': 'No users found.',
    'users.deactivateConfirm': 'Deactivate this user?',
    'users.userDeactivated': 'User deactivated.',
    'users.userUpdated': 'User updated.',
    'users.userCreated': 'User created.',

    'stock.in_stock': 'In Stock',
    'stock.low_stock': 'Low Stock',
    'stock.out_of_stock': 'Out of Stock',

    'batch.active': 'OK',
    'batch.near_expiry': 'Near Expiry',
    'batch.expired': 'Expired',
    'batch.depleted': 'Depleted',

    'movement.StockIn': 'StockIn',
    'movement.Sale': 'Sale',
    'movement.Adjustment': 'Adjustment',
    'movement.VoidReturn': 'VoidReturn',

    'payment.Cash': 'Cash',
    'payment.Card': 'Card',
    'payment.Insurance': 'Insurance',

    'saleStatus.Completed': 'Completed',
    'saleStatus.Voided': 'Voided',

    'api.sessionExpired': 'Session expired. Please sign in again.',
    'api.networkError': 'Unable to connect to the server. Please try again.',
    'api.requestFailed': 'Request failed ({status})',
    'api.unexpectedError': 'An unexpected error occurred.',
    'api.validationFailed': 'Validation failed',
    'api.invalidCredentials': 'Invalid email or password.',
    'api.currentPasswordIncorrect': 'Current password is incorrect.',
    'api.userNotFound': 'User {id} not found.',
    'api.supplierNotFound': 'Supplier {id} not found.',
    'api.productNotFound': 'Product {id} not found.',
    'api.productBarcodeNotFound': "Product with barcode '{barcode}' not found.",
    'api.categoryNotFound': 'Category {id} not found.',
    'api.batchNotFound': 'Batch {id} not found.',
    'api.saleNotFound': 'Sale {id} not found.',
    'api.stockInNotFound': 'Stock-In {id} not found.',
    'api.emailRegistered': "Email '{email}' is already registered.",
    'api.emailInUse': "Email '{email}' is already in use.",
    'api.supplierExists': "Supplier '{name}' already exists.",
    'api.categoryExists': "Category '{name}' already exists.",
    'api.skuExists': "SKU '{sku}' already exists.",
    'api.barcodeExists': "Barcode '{barcode}' already exists.",
    'api.activeSupplierNotFound': 'Active supplier {id} not found.',
    'api.activeProductNotFound': 'Active product {id} not found.',
    'api.supplierDeleteBlocked': 'Cannot delete supplier because it is linked to stock-in records. Deactivate it instead.',
    'api.categoryDeleteBlocked': 'Cannot delete category because it is linked to existing products. Deactivate it instead.',
    'api.saleEmpty': 'A sale must contain at least one item.',
    'api.saleDiscountNegative': 'DiscountAmount cannot be negative.',
    'api.saleDiscountTooLarge': 'DiscountAmount cannot exceed the gross total.',
    'api.saleVoidReasonRequired': 'VoidReason is required.',
    'api.saleAlreadyVoided': "Sale '{sale}' is already voided.",
    'api.pricePositive': 'Price must be greater than 0.',
    'api.reorderNonNegative': 'ReorderLevel cannot be negative.',
    'api.stockInEmpty': 'At least one batch line item is required.',
    'api.stockInBatchRequired': 'BatchNumber is required for every line item.',
    'api.stockInBatchExpired': "Batch '{batch}' is already expired (ExpiryDate must be in the future).",
    'api.stockInQuantityPositive': "Quantity must be greater than 0 for batch '{batch}'.",
    'api.stockInUnitCostPositive': "UnitCost must be greater than 0 for batch '{batch}'.",
    'api.stockInInsufficientStock': "Insufficient non-expired stock for '{name}' (SKU: {sku}). Requested: {requested}, Available: {available}.",
    'api.batchDeltaZero': 'QuantityDelta cannot be zero.',
    'api.batchReasonRequired': 'Reason is required for a stock adjustment.',
    'api.batchAdjustmentBelowZero': "Adjustment would drop batch '{batch}' quantity below zero (current: {current}, delta: {delta}).",
    'api.invalidPrice': "Product '{name}' has an invalid price."
  },

  ar: {
    'common.brand': 'PharmaPro',
    'common.appSubtitle': 'مركز PharmaPro للمبيعات والتحكم في المخزون',
    'common.currency': 'ج.م',
    'common.egp': 'ج.م',
    'common.save': 'حفظ',
    'common.cancel': 'إلغاء',
    'common.close': 'إغلاق',
    'common.edit': 'تعديل',
    'common.deactivate': 'تعطيل',
    'common.active': 'نشط',
    'common.inactive': 'غير نشط',
    'common.actions': 'الإجراءات',
    'common.status': 'الحالة',
    'common.previous': 'السابق',
    'common.next': 'التالي',
    'common.search': 'بحث',
    'common.add': 'إضافة',
    'common.print': 'طباعة',
    'common.processing': 'جارٍ المعالجة...',
    'common.loading': 'جارٍ التحميل...',
    'common.optional': 'اختياري',
    'common.required': 'مطلوب',
    'common.menu': 'القائمة',
    'common.language': 'اللغة',
    'common.switchToArabic': 'التبديل إلى العربية',
    'common.switchToEnglish': 'التبديل إلى الإنجليزية',
    'common.pageOf': 'صفحة {page} من {total}',
    'common.pageOfCount': 'صفحة {page} من {total} ({count} دواء)',
    'common.units': 'وحدات',
    'common.unit': 'وحدة',
    'common.unitsCount': '{count} وحدة',
    'common.items': 'عناصر',
    'common.item': 'عنصر',
    'common.daysShort': 'ي',
    'common.batchLabel': 'الدفعة:',
    'common.notAvailable': '—',
    'common.arrow': '→',

    'role.Admin': 'مدير النظام',
    'role.SalesClerk': 'موظف مبيعات',
    'role.StockManager': 'مسؤول مخزون',

    'nav.overview': 'نظرة عامة',
    'nav.dashboard': 'لوحة التحكم',
    'nav.pointOfSale': 'نقطة البيع',
    'nav.pos': 'نقطة البيع',
    'nav.sales': 'سجل المبيعات',
    'nav.catalogStock': 'الكتالوج والمخزون',
    'nav.products': 'المنتجات والفئات',
    'nav.inventory': 'المخزون والدفعات',
    'nav.stockIn': 'توريدات المخزون',
    'nav.suppliers': 'الموردون',
    'nav.movements': 'سجل الحركات',
    'nav.administration': 'الإدارة',
    'nav.users': 'إدارة المستخدمين',
    'nav.signOut': 'تسجيل الخروج',
    'nav.brandSub': 'المبيعات والمخزون',

    'page.login.title': 'تسجيل الدخول — PharmaPro',
    'page.dashboard.title': 'لوحة التحكم — PharmaPro',
    'page.products.title': 'دليل الأدوية — PharmaPro',
    'page.suppliers.title': 'الموردون — PharmaPro',
    'page.stockIn.title': 'توريدات المخزون — PharmaPro',
    'page.inventory.title': 'المخزون والدفعات — PharmaPro',
    'page.movements.title': 'سجل الحركات — PharmaPro',
    'page.pos.title': 'نقطة البيع — PharmaPro',
    'page.sales.title': 'سجل المبيعات — PharmaPro',
    'page.users.title': 'إدارة المستخدمين — PharmaPro',

    'login.email': 'البريد الإلكتروني',
    'login.password': 'كلمة المرور',
    'login.signIn': 'تسجيل الدخول',
    'login.signingIn': 'جارٍ تسجيل الدخول...',
    'login.quickDemo': 'تعبئة سريعة للحسابات التجريبية',
    'login.demoAdmin': 'مدير النظام',
    'login.demoSalesClerk': 'موظف مبيعات',
    'login.demoStockManager': 'مسؤول مخزون',

    'dashboard.pageTitle': 'لوحة التحكم والتحليلات',
    'dashboard.trend7': 'اتجاه المبيعات: آخر 7 أيام',
    'dashboard.trend30': 'اتجاه المبيعات: آخر 30 يوماً',
    'dashboard.expiry15': 'نافذة الانتهاء: 15 يوماً',
    'dashboard.expiry30': 'نافذة الانتهاء: 30 يوماً',
    'dashboard.expiry60': 'نافذة الانتهاء: 60 يوماً',
    'dashboard.openPos': 'فتح نقطة البيع',
    'dashboard.recordStockIn': 'تسجيل توريد مخزون',
    'dashboard.activeMedicines': 'الأدوية النشطة',
    'dashboard.activeUnitsAtCost': '{units} وحدة نشطة • {value} بالتكلفة',
    'dashboard.lowStockAlerts': 'تنبيهات المخزون المنخفض',
    'dashboard.atOrBelowReorder': 'عند حد إعادة الطلب أو أقل',
    'dashboard.nearExpiryBatches': 'دفعات قاربت على الانتهاء',
    'dashboard.expiredBatchWithStock': 'دفعة منتهية الصلاحية بها مخزون: {count}',
    'dashboard.expiredBatchesWithStock': 'دفعات منتهية الصلاحية بها مخزون: {count}',
    'dashboard.noExpiredStock': 'لا يوجد مخزون منتهي الصلاحية',
    'dashboard.todaysSales': 'مبيعات اليوم',
    'dashboard.todaySalesSummary': 'اليوم: {today} • الإجمالي: {total} ({revenue})',
    'dashboard.dailyTrend': 'اتجاه المبيعات المكتملة اليومية',
    'dashboard.topSelling': 'الأدوية الأكثر مبيعاً',
    'dashboard.restock': 'إعادة التوريد',
    'dashboard.viewBatches': 'عرض الدفعات',
    'dashboard.medicine': 'الدواء',
    'dashboard.available': 'المتاح',
    'dashboard.reorderAt': 'حد إعادة الطلب',
    'dashboard.medicineBatch': 'الدواء / الدفعة',
    'dashboard.expiry': 'انتهاء الصلاحية',
    'dashboard.remaining': 'المتبقي',
    'dashboard.noSalesData': 'لا توجد بيانات مبيعات في هذه الفترة.',
    'dashboard.noCompletedSalesWindow': 'لا توجد مبيعات مكتملة في هذه الفترة بعد.',
    'dashboard.noCompletedSalesPeriod': 'لا توجد مبيعات مكتملة في هذه الفترة بعد.',
    'dashboard.revenueSummary': 'إيراد • {count} مبيعات مكتملة',
    'dashboard.revenueSummaryPlural': 'إيراد • {count} مبيعات مكتملة',
    'dashboard.revenuePerDay': 'الإيراد (ج.م) يومياً',
    'dashboard.chartAria': 'رسم بياني للإيراد اليومي من المبيعات المكتملة',
    'dashboard.sold': 'مبيع: {count}',
    'dashboard.saleCount': '{count} مبيعات',
    'dashboard.saleCountPlural': '{count} مبيعات',
    'dashboard.noLowStock': 'جميع المنتجات أعلى من حد إعادة الطلب.',
    'dashboard.noExpiringBatches': 'لا توجد دفعات تنتهي في هذه الفترة.',
    'dashboard.batchNumber': 'الدفعة: {batch}',

    'products.pageTitle': 'المنتجات والفئات',
    'products.searchPlaceholder': 'ابحث بالاسم أو رمز الصنف أو الباركود...',
    'products.allCategories': 'كل الفئات',
    'products.allStockStatuses': 'كل حالات المخزون',
    'products.categories': 'الفئات',
    'products.addMedicine': '+ إضافة دواء',
    'products.addMedicineTitle': 'إضافة دواء',
    'products.editMedicineTitle': 'تعديل دواء',
    'products.noMedicines': 'لا توجد أدوية تطابق عوامل التصفية.',
    'products.sku': 'رمز الصنف *',
    'products.skuLabel': 'رمز الصنف: {sku}',
    'products.medicineName': 'اسم الدواء *',
    'products.barcode': 'الباركود',
    'products.sellingPrice': 'سعر البيع (ج.م) *',
    'products.reorderLevel': 'حد إعادة الطلب *',
    'products.category': 'الفئة *',
    'products.imageUrl': 'رابط الصورة',
    'products.saveMedicine': 'حفظ الدواء',
    'products.hide': 'إخفاء',
    'products.manageCategories': 'إدارة الفئات',
    'products.newCategoryName': 'اسم الفئة الجديدة',
    'products.description': 'الوصف',
    'products.categoryItems': '{count} عنصر',
    'products.deactivateConfirm': 'هل تريد تعطيل هذا الدواء؟ ستبقى المبيعات السابقة كما هي.',
    'products.medicineDeactivated': 'تم تعطيل الدواء.',
    'products.categoryDeactivated': 'تم تعطيل الفئة.',
    'products.medicineUpdated': 'تم تحديث الدواء.',
    'products.medicineAdded': 'تمت إضافة الدواء.',
    'products.categoryAdded': 'تمت إضافة الفئة.',

    'suppliers.pageTitle': 'دليل الموردين',
    'suppliers.searchPlaceholder': 'ابحث باسم المورد أو الهاتف أو البريد الإلكتروني...',
    'suppliers.addSupplier': '+ إضافة مورد',
    'suppliers.addSupplierTitle': 'إضافة مورد',
    'suppliers.editSupplierTitle': 'تعديل مورد',
    'suppliers.supplier': 'المورد',
    'suppliers.contactPerson': 'مسؤول التواصل',
    'suppliers.phone': 'الهاتف',
    'suppliers.email': 'البريد الإلكتروني',
    'suppliers.deliveries': 'التوريدات',
    'suppliers.status': 'الحالة',
    'suppliers.actions': 'الإجراءات',
    'suppliers.noSuppliers': 'لا يوجد موردون.',
    'suppliers.companyName': 'اسم الشركة *',
    'suppliers.address': 'العنوان',
    'suppliers.saveSupplier': 'حفظ المورد',
    'suppliers.deactivateConfirm': 'هل تريد تعطيل هذا المورد؟',
    'suppliers.supplierDeactivated': 'تم تعطيل المورد.',
    'suppliers.supplierUpdated': 'تم تحديث المورد.',
    'suppliers.supplierAdded': 'تمت إضافة المورد.',

    'stockIn.pageTitle': 'توريدات المخزون',
    'stockIn.recordNew': 'تسجيل توريد مخزون جديد',
    'stockIn.addBatchRow': '+ إضافة صف دفعة',
    'stockIn.supplier': 'المورد *',
    'stockIn.referencePo': 'رقم المرجع / أمر الشراء',
    'stockIn.referencePlaceholder': 'مثال: PO-2026-105',
    'stockIn.notes': 'ملاحظات',
    'stockIn.notesPlaceholder': 'ملاحظات التوريد (اختياري)',
    'stockIn.medicine': 'الدواء *',
    'stockIn.batchNumber': 'رقم الدفعة *',
    'stockIn.batchPlaceholder': 'B-001',
    'stockIn.expiryDate': 'تاريخ الانتهاء *',
    'stockIn.qty': 'الكمية *',
    'stockIn.unitCost': 'تكلفة الوحدة (ج.م) *',
    'stockIn.lineTotal': 'إجمالي السطر',
    'stockIn.totalDeliveryCost': 'إجمالي تكلفة التوريد:',
    'stockIn.confirm': 'تأكيد التوريد',
    'stockIn.pastDeliveries': 'توريدات المخزون السابقة',
    'stockIn.id': 'المعرف',
    'stockIn.date': 'التاريخ',
    'stockIn.supplierColumn': 'المورد',
    'stockIn.reference': 'المرجع',
    'stockIn.recordedBy': 'سجّله',
    'stockIn.batches': 'الدفعات',
    'stockIn.totalCost': 'التكلفة الإجمالية',
    'stockIn.noDeliveries': 'لا توجد توريدات بعد.',
    'stockIn.recorded': 'تم تسجيل توريد المخزون!',
    'stockIn.removeRow': 'حذف الصف',

    'inventory.pageTitle': 'المخزون والدفعات (FEFO)',
    'inventory.allProducts': 'كل المنتجات',
    'inventory.allBatchStatuses': 'كل حالات الدفعات (ترتيب FEFO)',
    'inventory.statusActive': 'سليم (نشط)',
    'inventory.receiveStockIn': '+ استلام توريد',
    'inventory.batchNumber': 'رقم الدفعة',
    'inventory.medicine': 'الدواء',
    'inventory.supplier': 'المورد',
    'inventory.expiryDate': 'تاريخ الانتهاء',
    'inventory.remainingReceived': 'المتبقي / المستلم',
    'inventory.unitCost': 'تكلفة الوحدة',
    'inventory.status': 'الحالة',
    'inventory.action': 'إجراء',
    'inventory.noBatches': 'لا توجد دفعات.',
    'inventory.adjust': 'تعديل',
    'inventory.adjustTitle': 'تعديل مخزون الدفعة',
    'inventory.quantityDelta': 'فرق الكمية (مثال: -5 تالف، +5 إعادة جرد) *',
    'inventory.reason': 'السبب (إلزامي) *',
    'inventory.reasonPlaceholder': 'مثال: تلف أثناء المناولة',
    'inventory.applyAdjustment': 'تطبيق التسوية',
    'inventory.batchInfo': 'الدفعة {batch} (المتبقي الحالي: {remaining})',
    'inventory.adjusted': 'تم تعديل مخزون الدفعة.',

    'movements.pageTitle': 'سجل تدقيق حركات المخزون',
    'movements.allProducts': 'كل المنتجات',
    'movements.allTypes': 'كل أنواع الحركة',
    'movements.timestamp': 'التاريخ والوقت',
    'movements.type': 'النوع',
    'movements.medicine': 'الدواء',
    'movements.batchNumber': 'رقم الدفعة',
    'movements.delta': 'التغيير',
    'movements.after': 'الرصيد بعد',
    'movements.referenceReason': 'المرجع / السبب',
    'movements.user': 'المستخدم',
    'movements.noMovements': 'لا توجد حركات مخزون تطابق عوامل التصفية.',

    'pos.pageTitle': 'نقطة البيع',
    'pos.scanPlaceholder': 'امسح الباركود (اضغط Enter) أو ابحث باسم الدواء / رمز الصنف...',
    'pos.currentCart': 'سلة البيع الحالية',
    'pos.clear': 'مسح',
    'pos.emptyCart': 'اضغط على دواء أو امسح الباركود لإضافة عناصر.',
    'pos.paymentMethod': 'طريقة الدفع',
    'pos.cash': 'نقدي',
    'pos.card': 'بطاقة',
    'pos.insurance': 'تأمين',
    'pos.discount': 'الخصم (ج.م)',
    'pos.total': 'الإجمالي',
    'pos.confirmSale': 'تأكيد وإتمام البيع',
    'pos.processing': 'جارٍ المعالجة...',
    'pos.receiptTitle': 'إيصال البيع',
    'pos.close': 'إغلاق',
    'pos.printReceipt': 'طباعة الإيصال',
    'pos.noMatchingMedicines': 'لا توجد أدوية نشطة مطابقة.',
    'pos.add': '+ إضافة',
    'pos.onlyUnitsAvailable': 'المتاح فقط {count} وحدات غير منتهية الصلاحية من {name}.',
    'pos.maxAvailableStock': 'أقصى مخزون متاح هو {count}.',
    'pos.saleCompleted': 'تم إتمام البيع!',
    'pos.receiptPharmacy': 'صيدلية PharmaPro',
    'pos.cashier': 'أمين الصندوق: {name}',
    'pos.item': 'الصنف',
    'pos.qty': 'الكمية',
    'pos.price': 'السعر',
    'pos.subtotal': 'الإجمالي الفرعي',
    'pos.fefo': 'FEFO: {batches}',
    'pos.discountLine': 'الخصم: -{amount}',
    'pos.totalPaid': 'إجمالي المدفوع: {amount}',

    'sales.pageTitle': 'سجل المبيعات والإيصالات',
    'sales.allStatuses': 'كل الحالات',
    'sales.completed': 'مكتملة',
    'sales.voided': 'ملغاة',
    'sales.newSale': '+ بيع جديد',
    'sales.saleNumber': 'رقم البيع',
    'sales.date': 'التاريخ',
    'sales.cashier': 'أمين الصندوق',
    'sales.payment': 'الدفع',
    'sales.items': 'العناصر',
    'sales.total': 'الإجمالي',
    'sales.status': 'الحالة',
    'sales.actions': 'الإجراءات',
    'sales.noSales': 'لا توجد مبيعات.',
    'sales.receipt': 'إيصال',
    'sales.receiptTitle': 'إيصال البيع',
    'sales.voidSale': 'إلغاء البيع',
    'sales.close': 'إغلاق',
    'sales.print': 'طباعة',
    'sales.voidWarning': 'إلغاء هذا البيع سيعيد كل الكميات المخصومة إلى دفعاتها الأصلية.',
    'sales.voidReason': 'سبب الإلغاء *',
    'sales.voidReasonPlaceholder': 'مثال: أعاد العميل عبوة غير مفتوحة',
    'sales.confirmVoid': 'تأكيد الإلغاء',
    'sales.voidedBy': 'ألغاه {name} في {date} — السبب: {reason}',
    'sales.medicine': 'الدواء',
    'sales.qty': 'الكمية',
    'sales.unitPrice': 'سعر الوحدة',
    'sales.fefoBreakdown': 'توزيع دفعات FEFO',
    'sales.subtotal': 'الإجمالي الفرعي',
    'sales.discountLine': 'الخصم: -{amount}',
    'sales.totalLine': 'الإجمالي: {amount}',
    'sales.voidedSuccess': 'تم إلغاء البيع واستعادة المخزون.',

    'users.pageTitle': 'إدارة المستخدمين',
    'users.searchPlaceholder': 'ابحث بالاسم أو البريد الإلكتروني...',
    'users.allRoles': 'كل الأدوار',
    'users.allStatuses': 'كل الحالات',
    'users.createUser': '+ إنشاء مستخدم',
    'users.createUserTitle': 'إنشاء مستخدم',
    'users.editUserTitle': 'تعديل مستخدم',
    'users.fullName': 'الاسم الكامل *',
    'users.email': 'البريد الإلكتروني *',
    'users.password': 'كلمة المرور *',
    'users.role': 'الدور *',
    'users.fullNameHeader': 'الاسم الكامل',
    'users.emailHeader': 'البريد الإلكتروني',
    'users.roleHeader': 'الدور',
    'users.created': 'تاريخ الإنشاء',
    'users.saveUser': 'حفظ المستخدم',
    'users.noUsers': 'لا يوجد مستخدمون.',
    'users.deactivateConfirm': 'هل تريد تعطيل هذا المستخدم؟',
    'users.userDeactivated': 'تم تعطيل المستخدم.',
    'users.userUpdated': 'تم تحديث المستخدم.',
    'users.userCreated': 'تم إنشاء المستخدم.',

    'stock.in_stock': 'متوفر',
    'stock.low_stock': 'مخزون منخفض',
    'stock.out_of_stock': 'غير متوفر',

    'batch.active': 'سليم',
    'batch.near_expiry': 'قارب الانتهاء',
    'batch.expired': 'منتهي الصلاحية',
    'batch.depleted': 'نافد',

    'movement.StockIn': 'توريد',
    'movement.Sale': 'بيع',
    'movement.Adjustment': 'تسوية',
    'movement.VoidReturn': 'إرجاع بعد الإلغاء',

    'payment.Cash': 'نقدي',
    'payment.Card': 'بطاقة',
    'payment.Insurance': 'تأمين',

    'saleStatus.Completed': 'مكتملة',
    'saleStatus.Voided': 'ملغاة',

    'api.sessionExpired': 'انتهت الجلسة. يرجى تسجيل الدخول مرة أخرى.',
    'api.networkError': 'تعذر الاتصال بالخادم. يرجى المحاولة مرة أخرى.',
    'api.requestFailed': 'فشل الطلب ({status})',
    'api.unexpectedError': 'حدث خطأ غير متوقع.',
    'api.validationFailed': 'فشل التحقق من البيانات',
    'api.invalidCredentials': 'البريد الإلكتروني أو كلمة المرور غير صحيحة.',
    'api.currentPasswordIncorrect': 'كلمة المرور الحالية غير صحيحة.',
    'api.userNotFound': 'المستخدم {id} غير موجود.',
    'api.supplierNotFound': 'المورد {id} غير موجود.',
    'api.productNotFound': 'المنتج {id} غير موجود.',
    'api.productBarcodeNotFound': "المنتج ذو الباركود '{barcode}' غير موجود.",
    'api.categoryNotFound': 'الفئة {id} غير موجودة.',
    'api.batchNotFound': 'الدفعة {id} غير موجودة.',
    'api.saleNotFound': 'البيع {id} غير موجود.',
    'api.stockInNotFound': 'توريد المخزون {id} غير موجود.',
    'api.emailRegistered': "البريد الإلكتروني '{email}' مسجل بالفعل.",
    'api.emailInUse': "البريد الإلكتروني '{email}' مستخدم بالفعل.",
    'api.supplierExists': "المورد '{name}' موجود بالفعل.",
    'api.categoryExists': "الفئة '{name}' موجودة بالفعل.",
    'api.skuExists': "رمز الصنف '{sku}' موجود بالفعل.",
    'api.barcodeExists': "الباركود '{barcode}' موجود بالفعل.",
    'api.activeSupplierNotFound': 'المورد النشط {id} غير موجود.',
    'api.activeProductNotFound': 'المنتج النشط {id} غير موجود.',
    'api.supplierDeleteBlocked': 'لا يمكن حذف المورد لأنه مرتبط بسجلات توريد. يمكنك تعطيله بدلاً من ذلك.',
    'api.categoryDeleteBlocked': 'لا يمكن حذف الفئة لأنها مرتبطة بمنتجات موجودة. يمكنك تعطيلها بدلاً من ذلك.',
    'api.saleEmpty': 'يجب أن يحتوي البيع على عنصر واحد على الأقل.',
    'api.saleDiscountNegative': 'لا يمكن أن يكون الخصم سالباً.',
    'api.saleDiscountTooLarge': 'لا يمكن أن يتجاوز الخصم الإجمالي قبل الخصم.',
    'api.saleVoidReasonRequired': 'سبب الإلغاء مطلوب.',
    'api.saleAlreadyVoided': "البيع '{sale}' ملغى بالفعل.",
    'api.pricePositive': 'يجب أن يكون السعر أكبر من 0.',
    'api.reorderNonNegative': 'لا يمكن أن يكون حد إعادة الطلب سالباً.',
    'api.stockInEmpty': 'مطلوب بند دفعة واحد على الأقل.',
    'api.stockInBatchRequired': 'رقم الدفعة مطلوب لكل بند.',
    'api.stockInBatchExpired': "الدفعة '{batch}' منتهية الصلاحية بالفعل (يجب أن يكون تاريخ الانتهاء في المستقبل).",
    'api.stockInQuantityPositive': "يجب أن تكون الكمية أكبر من 0 للدفعة '{batch}'.",
    'api.stockInUnitCostPositive': "يجب أن تكون تكلفة الوحدة أكبر من 0 للدفعة '{batch}'.",
    'api.stockInInsufficientStock': "المخزون غير المنتهي الصلاحية غير كافٍ لـ '{name}' (رمز الصنف: {sku}). المطلوب: {requested}، المتاح: {available}.",
    'api.batchDeltaZero': 'لا يمكن أن يكون فرق الكمية صفراً.',
    'api.batchReasonRequired': 'السبب مطلوب لتسوية المخزون.',
    'api.batchAdjustmentBelowZero': "ستؤدي التسوية إلى خفض كمية الدفعة '{batch}' إلى أقل من صفر (الحالي: {current}، الفرق: {delta}).",
    'api.invalidPrice': "سعر المنتج '{name}' غير صالح."
  }
};

let currentLanguage = readStoredLanguage();

function readStoredLanguage() {
  try {
    const stored = localStorage.getItem(STORAGE_KEY);
    return SUPPORTED_LANGUAGES.includes(stored) ? stored : DEFAULT_LANGUAGE;
  } catch {
    return DEFAULT_LANGUAGE;
  }
}

function normalizeLanguage(lang) {
  return SUPPORTED_LANGUAGES.includes(lang) ? lang : DEFAULT_LANGUAGE;
}

function interpolate(value, params = {}) {
  return String(value).replace(/\{(\w+)\}/g, (match, key) =>
    Object.prototype.hasOwnProperty.call(params, key) ? String(params[key]) : match
  );
}

export function getLanguage() {
  return currentLanguage;
}

export function t(key, params = {}) {
  const languageTable = translations[currentLanguage] || translations[DEFAULT_LANGUAGE];
  const fallbackTable = translations[DEFAULT_LANGUAGE];
  const value = languageTable[key] ?? fallbackTable[key] ?? key;
  return interpolate(value, params);
}

export function formatNumber(value, options = {}) {
  const locale = currentLanguage === 'ar' ? 'ar-EG-u-nu-latn' : 'en-GB';
  const number = Number(value);
  return new Intl.NumberFormat(locale, options).format(Number.isFinite(number) ? number : 0);
}

export function formatDate(iso, options = { year: 'numeric', month: 'short', day: 'numeric' }) {
  if (!iso) return t('common.notAvailable');
  const date = new Date(iso);
  if (Number.isNaN(date.getTime())) return t('common.notAvailable');
  const locale = currentLanguage === 'ar' ? 'ar-EG-u-nu-latn' : 'en-GB';
  return new Intl.DateTimeFormat(locale, options).format(date);
}

export function formatDateTime(iso) {
  return formatDate(iso, {
    year: 'numeric',
    month: 'short',
    day: 'numeric',
    hour: '2-digit',
    minute: '2-digit'
  });
}

export function formatMoney(value) {
  const amount = formatNumber(value, { minimumFractionDigits: 2, maximumFractionDigits: 2 });
  return `${amount} ${t('common.currency')}`;
}

function ensureArabicFont() {
  if (currentLanguage !== 'ar' || document.getElementById('arabic-font')) return;
  const link = document.createElement('link');
  link.id = 'arabic-font';
  link.rel = 'stylesheet';
  link.href = 'https://fonts.googleapis.com/css2?family=Cairo:wght@400;500;600;700&display=swap';
  document.head.appendChild(link);
}

function applyDocumentLanguage() {
  document.documentElement.lang = currentLanguage;
  document.documentElement.dir = currentLanguage === 'ar' ? 'rtl' : 'ltr';
  document.documentElement.classList.toggle('lang-ar', currentLanguage === 'ar');
  ensureArabicFont();
}

export function applyTranslations(root = document) {
  if (!root || typeof root.querySelectorAll !== 'function') return;

  root.querySelectorAll('[data-i18n]').forEach(el => {
    el.textContent = t(el.dataset.i18n);
  });

  root.querySelectorAll('[data-i18n-placeholder]').forEach(el => {
    el.setAttribute('placeholder', t(el.dataset.i18nPlaceholder));
  });

  root.querySelectorAll('[data-i18n-title]').forEach(el => {
    el.setAttribute('title', t(el.dataset.i18nTitle));
  });

  root.querySelectorAll('[data-i18n-aria-label]').forEach(el => {
    el.setAttribute('aria-label', t(el.dataset.i18nAriaLabel));
  });
}

export function setLanguage(lang, { persist = true } = {}) {
  const next = normalizeLanguage(lang);
  currentLanguage = next;

  if (persist) {
    try { localStorage.setItem(STORAGE_KEY, next); } catch { /* storage can be unavailable */ }
  }

  applyDocumentLanguage();
  applyTranslations();
  document.dispatchEvent(new CustomEvent('languageChanged', {
    detail: { language: next }
  }));
}

export function toggleLanguage() {
  setLanguage(currentLanguage === 'ar' ? 'en' : 'ar');
}

export function localizeApiMessage(message) {
  if (!message) return t('api.unexpectedError');

  const exact = {
    'Session expired. Please sign in again.': 'api.sessionExpired',
    'An unexpected error occurred.': 'api.unexpectedError',
    'Validation failed': 'api.validationFailed',
    'Invalid email or password.': 'api.invalidCredentials',
    'Current password is incorrect.': 'api.currentPasswordIncorrect',
    'Cannot delete supplier because it is linked to stock-in records. Deactivate it instead.': 'api.supplierDeleteBlocked',
    'Cannot delete category because it is linked to existing products. Deactivate it instead.': 'api.categoryDeleteBlocked',
    'At least one batch line item is required.': 'api.stockInEmpty',
    'BatchNumber is required for every line item.': 'api.stockInBatchRequired',
    'A sale must contain at least one item.': 'api.saleEmpty',
    'DiscountAmount cannot be negative.': 'api.saleDiscountNegative',
    'DiscountAmount cannot exceed the gross total.': 'api.saleDiscountTooLarge',
    'VoidReason is required.': 'api.saleVoidReasonRequired',
    'Price must be greater than 0.': 'api.pricePositive',
    'ReorderLevel cannot be negative.': 'api.reorderNonNegative',
    'QuantityDelta cannot be zero.': 'api.batchDeltaZero',
    'Reason is required for a stock adjustment.': 'api.batchReasonRequired'
  };

  if (exact[message]) return t(exact[message]);

  const patterns = [
    [/^User (.+) not found\.$/, m => t('api.userNotFound', { id: m[1] })],
    [/^Supplier (.+) not found\.$/, m => t('api.supplierNotFound', { id: m[1] })],
    [/^Product (.+) not found\.$/, m => t('api.productNotFound', { id: m[1] })],
    [/^Product with barcode '(.+)' not found\.$/, m => t('api.productBarcodeNotFound', { barcode: m[1] })],
    [/^Category (.+) not found\.$/, m => t('api.categoryNotFound', { id: m[1] })],
    [/^Batch (.+) not found\.$/, m => t('api.batchNotFound', { id: m[1] })],
    [/^Sale (.+) not found\.$/, m => t('api.saleNotFound', { id: m[1] })],
    [/^Stock-In (.+) not found\.$/, m => t('api.stockInNotFound', { id: m[1] })],
    [/^Email '(.+)' is already registered\.$/, m => t('api.emailRegistered', { email: m[1] })],
    [/^Email '(.+)' is already in use\.$/, m => t('api.emailInUse', { email: m[1] })],
    [/^Supplier '(.+)' already exists\.$/, m => t('api.supplierExists', { name: m[1] })],
    [/^Category '(.+)' already exists\.$/, m => t('api.categoryExists', { name: m[1] })],
    [/^SKU '(.+)' already exists\.$/, m => t('api.skuExists', { sku: m[1] })],
    [/^Barcode '(.+)' already exists\.$/, m => t('api.barcodeExists', { barcode: m[1] })],
    [/^Active supplier (.+) not found\.$/, m => t('api.activeSupplierNotFound', { id: m[1] })],
    [/^Active product (.+) not found\.$/, m => t('api.activeProductNotFound', { id: m[1] })],
    [/^Batch '(.+)' is already expired \(ExpiryDate must be in the future\)\.$/, m => t('api.stockInBatchExpired', { batch: m[1] })],
    [/^Quantity must be greater than 0 for batch '(.+)'\.$/, m => t('api.stockInQuantityPositive', { batch: m[1] })],
    [/^UnitCost must be greater than 0 for batch '(.+)'\.$/, m => t('api.stockInUnitCostPositive', { batch: m[1] })],
    [/^Sale '(.+)' is already voided\.$/, m => t('api.saleAlreadyVoided', { sale: m[1] })],
    [/^Product '(.+)' has an invalid price\.$/, m => t('api.invalidPrice', { name: m[1] })],
    [/^Insufficient non-expired stock for '(.+)' \(SKU: (.+)\)\. Requested: (.+), Available: (.+)\.$/, m =>
      t('api.stockInInsufficientStock', { name: m[1], sku: m[2], requested: m[3], available: m[4] })
    ],
    [/^Adjustment would drop batch '(.+)' quantity below zero \(current: (.+), delta: (.+)\)\.$/, m =>
      t('api.batchAdjustmentBelowZero', { batch: m[1], current: m[2], delta: m[3] })
    ]
  ];

  for (const [pattern, resolve] of patterns) {
    const match = message.match(pattern);
    if (match) return resolve(match);
  }

  return message;
}

export const i18n = {
  t,
  getLanguage,
  setLanguage,
  toggleLanguage,
  applyTranslations,
  localizeApiMessage,
  formatNumber,
  formatDate,
  formatDateTime,
  formatMoney
};

function initialize() {
  applyDocumentLanguage();
  applyTranslations();
}

if (document.readyState === 'loading') {
  document.addEventListener('DOMContentLoaded', initialize, { once: true });
} else {
  initialize();
}
