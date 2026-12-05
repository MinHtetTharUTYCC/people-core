// API response wrapper type (matching PeopleCore.Api)
export interface ApiResponse<T> {
	success: boolean;
	data: T | null;
	message: string | null;
	errors: ValidationError[];
}

export interface ValidationError {
	field: string;
	message: string;
}

// Employee types
export interface Employee {
	id: number;
	firstName: string;
	lastName: string;
	email: string;
	phoneNumber?: string;
	dateOfBirth?: string;
	hireDate?: string;
	departmentId?: number;
	positionId?: number;
	status: 'Active' | 'Inactive' | 'Terminated';
}

export interface Department {
	id: number;
	name: string;
	code: string;
	parentDepartmentId?: number;
}

export interface Position {
	id: number;
	title: string;
	description?: string;
	departmentId: number;
	salaryGrade?: string;
}

// Leave types
export interface LeaveType {
	id: number;
	name: string;
	code: string;
	defaultDays: number;
	isPaid: boolean;
}

export interface LeaveRequest {
	id: number;
	employeeId: number;
	leaveTypeId: number;
	startDate: string;
	endDate: string;
	reason?: string;
	status: 'Pending' | 'Approved' | 'Rejected';
	approvedBy?: string;
	approvedAt?: string;
}

// Attendance types
export interface AttendanceRecord {
	id: number;
	employeeId: number;
	date: string;
	clockIn?: string;
	clockOut?: string;
	breakMinutes: number;
	status: 'Present' | 'Absent' | 'Late' | 'HalfDay';
}

// Payroll types
export interface SalaryComponent {
	id: number;
	employeeId: number;
	type: 'Basic' | 'Allowance' | 'Deduction';
	name: string;
	amount: number;
	isFixed: boolean;
}

export interface PayRun {
	id: number;
	employeeId: number;
	periodStart: string;
	periodEnd: string;
	grossPay: number;
	totalDeductions: number;
	netPay: number;
	status: 'Draft' | 'Processed' | 'Paid';
}
