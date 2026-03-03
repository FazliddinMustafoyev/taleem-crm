export interface PaymentDto {
    id: number;
    studentId: number;
    studentName: string;
    paymentDate: string;
    warningDate: string;
    amount: number;
    status: number;
    leftAmount: number | null;
    bonus: number | null;
}

export interface CreatePaymentDto {
    studentId: number;
    amount: number;
    status: number;
    bonus: number | null;
}

export interface UpdatePaymentDto {
    amount: number;
    status: number;
    leftAmount: number | null;
    bonus: number | null;
}
