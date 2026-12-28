export interface Customer {
  id: string;
  firstName: string;
  lastName: string;
  address: string;
  email: string;
}

export type UpdateCustomerRequest = Omit<Customer, 'id'>;

export interface CreateCustomerRequest extends UpdateCustomerRequest {
  password: string;
}
