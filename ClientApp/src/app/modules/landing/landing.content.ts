// Everything a non-developer is likely to change on the landing page lives here:
// contact details, plan prices and features, module cards and FAQ.

export const CONTACT = {
  phone: '+88 01755948794',
  email: '', // fill in to show an email address and "Email us" buttons
};

export interface Plan {
  id: string;
  name: string;
  tagline: string;
  /** Monthly price in BDT. null shows "Contact us"; 0 shows "Free". */
  price: number | null;
  priceNote: string;
  cta: string;
  popular?: boolean;
  features: string[];
}

export const PLANS: Plan[] = [
  {
    id: 'demo',
    name: 'Demo',
    tagline: 'Try it before you decide',
    price: 0,
    priceNote: 'Guided trial with sample data',
    cta: 'Request a demo',
    features: [
      'Walkthrough of every module',
      'Sample students and fee data',
      'Admin and student portal access',
      'Setup questions answered',
    ],
  },
  {
    id: 'basic',
    name: 'Basic',
    tagline: 'For small schools getting started',
    price: null,
    priceNote: 'per month',
    cta: 'Choose Basic',
    features: [
      'Student admission and profiles',
      'Classes, sections, shifts and groups',
      'Fee heads and bill processing',
      'Fee collection and money receipts',
      'Single branch',
    ],
  },
  {
    id: 'standard',
    name: 'Standard',
    tagline: 'For growing institutes',
    price: null,
    priceNote: 'per month',
    cta: 'Choose Standard',
    popular: true,
    features: [
      'Everything in Basic',
      'Exam marks and grading scales',
      'Admit cards',
      'Teacher management',
      'Student portal',
      'Attendance device integration',
    ],
  },
  {
    id: 'premium',
    name: 'Premium',
    tagline: 'For multi-branch institutions',
    price: null,
    priceNote: 'per month',
    cta: 'Choose Premium',
    features: [
      'Everything in Standard',
      'Cash book, bank book and ledgers',
      'Trial balance, income statement, balance sheet',
      'bKash online fee payment',
      'Multiple branches',
      'Role based access control',
    ],
  },
];

export const MODULES = [
  {
    icon: 'pi-user-plus',
    title: 'Admission',
    text: 'Take applications online and turn them into student records.',
  },
  {
    icon: 'pi-users',
    title: 'Students',
    text: 'Profiles by session, class, section, shift and group.',
  },
  {
    icon: 'pi-wallet',
    title: 'Fees & billing',
    text: 'Fee templates, monthly bill runs and dues per student.',
  },
  {
    icon: 'pi-receipt',
    title: 'Collection',
    text: 'Collect one or many months and print the money receipt.',
  },
  {
    icon: 'pi-book',
    title: 'Exams & results',
    text: 'Mark entry, grading scales and admit cards.',
  },
  {
    icon: 'pi-calculator',
    title: 'Accounting',
    text: 'Cash book, bank book, trial balance and statements.',
  },
  {
    icon: 'pi-clock',
    title: 'Attendance',
    text: 'Read punches from attendance devices.',
  },
  {
    icon: 'pi-shield',
    title: 'Users & roles',
    text: 'Decide who can see and change each screen.',
  },
];

export const STEPS = [
  {
    title: 'Set up your institute',
    text: 'Add branches, sessions, classes, sections and fee heads.',
  },
  {
    title: 'Bring in students',
    text: 'Admit them one by one or upload a spreadsheet.',
  },
  {
    title: 'Run daily work',
    text: 'Process bills, collect fees, enter marks and track attendance.',
  },
  {
    title: 'See the reports',
    text: 'Check collections, dues and accounts whenever you need them.',
  },
];

export const FAQS = [
  {
    q: 'What is in the demo?',
    a: 'A guided look at the system with sample data, so you can see your own daily tasks before choosing a plan.',
  },
  {
    q: 'Can we move to a bigger plan later?',
    a: 'Yes. Your data stays where it is; the extra modules are switched on for your institute.',
  },
  {
    q: 'Can we import our current students?',
    a: 'Yes. Students can be uploaded from an Excel file.',
  },
  {
    q: 'Do students get their own login?',
    a: 'The student portal shows fees, results, attendance, routine and admit card.',
  },
];

/** Illustrative numbers for the product preview in the hero; not real data. */
export const PREVIEW = [
  {
    id: 'fees',
    label: 'Fees',
    icon: 'pi-wallet',
    stats: [
      { label: 'Collected today', value: '৳ 48,500' },
      { label: 'Due this month', value: '৳ 1,12,000' },
      { label: 'Receipts', value: '37' },
    ],
    columns: ['Student', 'Class', 'Status'],
    rows: [
      ['Ayesha Rahman', 'Six - A', 'Paid'],
      ['Tanvir Hasan', 'Eight - B', 'Due'],
      ['Nusrat Jahan', 'Nine - Sci', 'Paid'],
      ['Rakib Islam', 'Seven - A', 'Paid'],
    ],
  },
  {
    id: 'students',
    label: 'Students',
    icon: 'pi-users',
    stats: [
      { label: 'Active students', value: '1,240' },
      { label: 'New admissions', value: '86' },
      { label: 'Sections', value: '32' },
    ],
    columns: ['Student', 'Class', 'Status'],
    rows: [
      ['Sadia Akter', 'Five - B', 'Active'],
      ['Mehedi Hasan', 'Ten - Com', 'Active'],
      ['Farhan Kabir', 'Six - A', 'Pending'],
      ['Lamia Sultana', 'Eight - A', 'Active'],
    ],
  },
  {
    id: 'results',
    label: 'Results',
    icon: 'pi-book',
    stats: [
      { label: 'Marks entered', value: '92%' },
      { label: 'Pass rate', value: '96%' },
      { label: 'Admit cards', value: '410' },
    ],
    columns: ['Subject', 'Class', 'Status'],
    rows: [
      ['Mathematics', 'Nine - Sci', 'Published'],
      ['English', 'Nine - Sci', 'Published'],
      ['Physics', 'Ten - Sci', 'Pending'],
      ['Bangla', 'Eight - B', 'Published'],
    ],
  },
];
