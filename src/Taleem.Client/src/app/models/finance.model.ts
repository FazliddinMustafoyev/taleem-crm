export interface DashboardStats {
    totalStudentIncome: number;
    totalTeacherSalaries: number;
    totalExpenses: number;
    netProfit: number;
    teacherStats: TeacherStat[];
    studentGrowth: MonthlyComparison[];
}

export interface TeacherStat {
    teacherId: number;
    teacherName: string;
    studentCount: number;
    totalMonthlySalary: number;
    totalAdvances: number;
    remainingSalary: number;
}

export interface MonthlyComparison {
    monthName: string;
    studentCount: number;
    difference: number;
}

export interface Expense {
    id?: number;
    title: string;
    description?: string;
    amount: number;
    expenseDate: string;
    category: string;
}

export interface TeacherAdvance {
    id?: number;
    teacherId: number;
    teacherName?: string;
    amount: number;
    advanceDate: string;
    description?: string;
}
