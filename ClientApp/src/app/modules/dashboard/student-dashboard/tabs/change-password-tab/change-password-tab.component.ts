import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ProfileService } from '../../../../../core/services/profile.service';
import { ToastService } from '../../../../../core/services/toast.service';

type PasswordField = 'currentPassword' | 'newPassword' | 'confirmPassword';

@Component({
  selector: 'app-student-dashboard-tab-change-password',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './change-password-tab.component.html',
  styleUrl: './change-password-tab.component.scss',
})
export class ChangePasswordTabComponent {
  private readonly profileService = inject(ProfileService);
  private readonly toastService = inject(ToastService);

  /** Same minimum the server enforces. */
  readonly minLength = 6;

  readonly fields: { key: PasswordField; label: string; autocomplete: string }[] = [
    { key: 'currentPassword', label: 'Current Password', autocomplete: 'current-password' },
    { key: 'newPassword', label: 'New Password', autocomplete: 'new-password' },
    { key: 'confirmPassword', label: 'Confirm New Password', autocomplete: 'new-password' },
  ];

  readonly form = new FormGroup({
    currentPassword: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    newPassword: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.minLength(this.minLength)],
    }),
    confirmPassword: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
  });

  visible: Record<PasswordField, boolean> = {
    currentPassword: false,
    newPassword: false,
    confirmPassword: false,
  };

  isSaving = false;

  errorFor(key: PasswordField): string {
    const control = this.form.controls[key];
    if (!control.touched) return '';
    const { currentPassword, newPassword } = this.form.getRawValue();

    if (control.hasError('required')) return 'This field is required.';
    if (control.hasError('minlength')) return `Use at least ${this.minLength} characters.`;
    if (key === 'newPassword' && control.value === currentPassword) {
      return 'New password must be different from the current password.';
    }
    if (key === 'confirmPassword' && control.value !== newPassword) {
      return 'Passwords do not match.';
    }
    return '';
  }

  reset(): void {
    this.form.reset();
    this.visible = { currentPassword: false, newPassword: false, confirmPassword: false };
  }

  submit(): void {
    if (this.isSaving) return;

    this.form.markAllAsTouched();
    if (this.fields.some((field) => this.errorFor(field.key))) return;

    this.isSaving = true;
    this.profileService.changeMyPassword(this.form.getRawValue()).subscribe({
      next: (res) => {
        this.isSaving = false;
        if (!res?.isSuccess) {
          this.showFailure(res);
          return;
        }
        this.reset();
        this.toastService.success('Password changed successfully.');
      },
      error: (err) => {
        this.isSaving = false;
        this.showFailure(err?.error);
      },
    });
  }

  private showFailure(res: any): void {
    this.toastService.error(
      res?.notificationMessage || res?.errors?.[0] || 'Password was not changed.',
    );
  }
}
