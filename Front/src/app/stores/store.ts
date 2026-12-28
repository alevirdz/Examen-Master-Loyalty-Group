export interface Store {
  id: string;
  branchName: string;
  address: string;
}

export type StoreRequest = Omit<Store, 'id'>;
