export interface User {
  userId: number;
  name: string;
  email: string;
  roleId: number;
  roleName?: string;
  isApproved: boolean;
}

export interface Customer extends User {
  address?: string;
  phone?: string;
  income?: number;
}

export interface LoanOfficer extends User {
  experience?: number;
}

export interface LoginResponse {
  token: string;
  message: string;
}

export interface LoanRequest {
  requestId: number;
  loanId: number;
  status: string;
  requestedDate: string;
}

export interface Loan {
  loanId: number;
  loanType: string;
  amount: number;
  duration: number;
}

export interface BackgroundVerification {
  verificationId: number;
  loanId: number;
  officerId: number;
  status: string;
  remarks: string;
  verifiedDate?: string;
}

export interface LoanVerification {
  loanVerificationId: number;
  loanId: number;
  officerId: number;
  status: string;
  remarks: string;
  verifiedDate?: string;
}
