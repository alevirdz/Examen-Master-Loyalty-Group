import { Directive, OnInit } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { CrudApiService } from './http/crud-api.service';
import { getErrorMessage } from './http/get-error-message';

@Directive()
export abstract class CrudPageDirective<TCreateRequest, TUpdateRequest, TResponse extends { id: string }>
  implements OnInit {
  records: TResponse[] = [];
  editedRecord: TResponse | null = null;
  errorMessage = '';
  isLoading = true;
  isSaving = false;

  abstract readonly form: FormGroup;

  protected constructor(private crudApi: CrudApiService<TCreateRequest, TUpdateRequest, TResponse>) {}

  async ngOnInit(): Promise<void> {
    await this.runAndShowErrors(() => this.loadRecords());
    this.isLoading = false;
  }

  editRecord(record: TResponse): void {
    this.errorMessage = '';
    this.editedRecord = record;
    this.fillForm(record);
  }

  clearForm(): void {
    this.errorMessage = '';
    this.editedRecord = null;
    this.resetForm();
  }

  async saveRecord(): Promise<void> {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSaving = true;
    await this.runAndShowErrors(async () => {
      this.editedRecord = await this.sendForm();
      await this.completeSave(this.editedRecord);
      await this.loadRecords();
      this.clearForm();
    });
    this.isSaving = false;
  }

  async deleteRecord(record: TResponse, recordName: string): Promise<void> {
    if (!confirm(`¿Eliminar ${recordName}?`)) {
      return;
    }

    await this.runAndShowErrors(async () => {
      await this.crudApi.delete(record.id);
      await this.loadRecords();

      if (this.editedRecord?.id === record.id) {
        this.clearForm();
      }
    });
  }

  protected abstract fillForm(record: TResponse): void;

  protected abstract resetForm(): void;

  protected async completeSave(record: TResponse): Promise<void> {}

  protected async loadRecords(): Promise<void> {
    this.records = await this.crudApi.getAll();
  }

  protected async runAndShowErrors(action: () => Promise<void>): Promise<void> {
    this.errorMessage = '';

    try {
      await action();
    } catch (error) {
      this.errorMessage = getErrorMessage(error);
    }
  }

  private sendForm(): Promise<TResponse> {
    return this.editedRecord
      ? this.crudApi.update(this.editedRecord.id, this.form.value)
      : this.crudApi.create(this.form.value);
  }
}
