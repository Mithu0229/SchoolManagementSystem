import { Component, OnInit, signal } from '@angular/core';
import { MenuItem } from 'primeng/api';
import { Router, RouterModule } from '@angular/router';
import { map, Observable } from 'rxjs';
import {
  FormControl,
  FormGroup,
  FormsModule,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { LayoutService } from '../../service/layout.service';
import { AuthService } from '../../../../../core/services/auth.service';
import { TenantService } from '../../../../../core/services/tenant.service';
import { ToastService } from '../../../../../core/services/toast.service';
import { Severity } from '../../../../../core/enums/toast-severity.enum';
import { ToastModule } from 'primeng/toast';
import { InputTextModule } from 'primeng/inputtext';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { MenuModule } from 'primeng/menu';
import { Logo } from '../../../../components/icons/logo';
import { StyleClassModule } from 'primeng/styleclass';
import { CommonModule } from '@angular/common';
import { SelectModule } from 'primeng/select';
import { DividerModule } from 'primeng/divider';
import { UserService } from '../../../../../core/services/user.service';
import { TextareaModule } from 'primeng/textarea';
import {
  MyProfile,
  ProfileService,
} from '../../../../../core/services/profile.service';

@Component({
  selector: 'app-topbar-new',
  templateUrl: './app-topbar-new.component.html',
  imports: [
    RouterModule,
    CommonModule,
    StyleClassModule,
    DividerModule,
    Logo,
    MenuModule,
    DialogModule,
    ButtonModule,
    InputTextModule,
    FormsModule,
    ToastModule,
    ReactiveFormsModule,
    SelectModule,
    TextareaModule,
  ],
  styleUrls: ['./app-topbar-new.component.scss'],
})
export class AppTopbarNew implements OnInit {
  menuItems!: MenuItem[];
  tenantLogoUrl$: Observable<string | undefined>;
  changePasswordDialog = false;
  isChangingPassword = false;
  userProfileDialog = false;
  transferRoleDialog = false;
  isTransferRole = false;
  employees: any[] = [];
  currentUser: any;
  tenantId: string | null = null;
  selectedEmployee: any;

  readonly minPasswordLength = 6;

  changePasswordForm = new FormGroup({
    currentPassword: new FormControl('', [Validators.required]),
    newPassword: new FormControl('', [
      Validators.required,
      Validators.minLength(6),
    ]),
    confirmPassword: new FormControl('', [Validators.required]),
  });

  // Profile dialog state
  profile: MyProfile | null = null;
  isLoadingProfile = false;
  isEditingProfile = false;
  isSavingProfile = false;
  activeProfileTab: 'info' | 'password' = 'info';
  showPassword = { current: false, new: false, confirm: false };

  profileForm = new FormGroup({
    firstName: new FormControl('', [Validators.required]),
    lastName: new FormControl('', [Validators.required]),
    phoneNumber: new FormControl('', [Validators.required]),
    address: new FormControl<string | null>(''),
  });

  transferRoleForm = new FormGroup({
    password: new FormControl('', [Validators.required]),
    employee: new FormControl<any>(null, [Validators.required]),
  });

  constructor(
    public layoutService: LayoutService,
    private readonly authService: AuthService,
    private readonly router: Router,
    private readonly tenantService: TenantService,
    private readonly toastService: ToastService,
    private readonly userService: UserService,
    private readonly profileService: ProfileService,
  ) {
    this.tenantLogoUrl$ = this.getTenantLogoUrl();
    this.currentUser = this.authService.getCurrentUser();
  }

  ngOnInit(): void {
    this.loadTenantProfile();
    this.initializeMenuItems();
    this.loadCurrentUser();
  }
  private loadEmployees(): void {
    // this.userService.getUsersByTenant().subscribe({
    //     next: (response) => {
    //         if (response.isSuccess) {
    //             this.employees = response?.data || [];
    //         } else {
    //             this.toastService.error(response.errors?.[0] || 'Failed to load employees', Severity.ERROR);
    //         }
    //     },
    //     error: (error) => {
    //         console.error('Failed to load employees:', error);
    //         this.toastService.error('Failed to load employees', Severity.ERROR);
    //     }
    // });
  }

  loadEmployeeDetails(): void {
    this.selectedEmployee = this.transferRoleForm.get('employee')?.value;
  }

  private getTenantLogoUrl(): Observable<string | undefined> {
    return this.tenantService.currentTenant$.pipe(
      map((tenant) => tenant?.logoUrl),
      map((url) => (url === null ? undefined : url)),
    );
  }

  private loadTenantProfile(): void {
    this.tenantService.loadTenantProfile().catch((error) => {
      console.error('Failed to load tenant profile:', error);
    });
  }

  private loadCurrentUser(): void {
    this.authService
      .loadCurrentUserDetails()
      .then(() => {
        this.currentUser = this.authService.getCurrentUser();
        this.tenantId = this.currentUser?.userLoginInfo?.tenantId || null;
      })
      .catch((error) => {
        console.error('Failed to load current user profile:', error);
      });
  }

  private initializeMenuItems(): void {
    this.menuItems = [
      {
        label: 'Knowledge Base',
        icon: 'pi pi-book',
        command: () => this.router.navigate(['/admin/knowledge-base']),
      },
      { separator: true },
      {
        label: 'User Profile',
        icon: 'pi pi-user',
        command: () => this.showUserProfileDialog(),
      },
      { separator: true },
      {
        label: 'Log Out',
        icon: 'pi pi-sign-out',
        command: () => this.logOut(),
      },
    ];
  }

  public get roleNames(): string {
    return (
      this.currentUser?.roles?.map((role: any) => role.roleName).join(',') || ''
    );
  }

  public get isTenantAdmin(): boolean {
    return (
      this.currentUser?.roles?.some((role: any) => role.roleName === 'Admin') ||
      false
    );
  }

  public get tenantName(): string | null {
    return this.currentUser?.userLoginInfo?.tenantName || null;
  }

  toggleDarkMode(): void {
    this.layoutService.layoutConfig.update((state) => ({
      ...state,
      darkTheme: !state.darkTheme,
    }));
  }

  logOut(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }

  showUserProfileDialog(): void {
    this.activeProfileTab = 'info';
    this.isEditingProfile = false;
    this.resetPasswordForm();
    this.userProfileDialog = true;
    this.loadMyProfile();
  }

  onProfileDialogHide(): void {
    this.isEditingProfile = false;
    this.resetPasswordForm();
  }

  setProfileTab(tab: 'info' | 'password'): void {
    this.activeProfileTab = tab;
    if (tab === 'password') this.isEditingProfile = false;
  }

  public get initials(): string {
    const name: string =
      this.profile?.fullName || this.currentUser?.userLoginInfo?.userName || '';
    const parts = name.trim().split(/\s+/).filter(Boolean);
    return (
      parts
        .slice(0, 2)
        .map((p) => p[0].toUpperCase())
        .join('') || 'U'
    );
  }

  public get roleList(): string[] {
    return this.currentUser?.roles?.map((role: any) => role.roleName) || [];
  }

  public get hasStudentProfile(): boolean {
    const id = this.currentUser?.userLoginInfo?.studentId;
    return !!id && id !== '00000000-0000-0000-0000-000000000000';
  }

  public get passwordMismatch(): boolean {
    const confirm = this.changePasswordForm.get('confirmPassword');
    return (
      !!confirm?.value &&
      !!confirm.touched &&
      confirm.value !== this.changePasswordForm.get('newPassword')?.value
    );
  }

  private errorMessage(res: any, fallback: string): string {
    return (
      res?.notificationMessage ||
      res?.errors?.[0] ||
      res?.error?.notificationMessage ||
      res?.error?.errors?.[0] ||
      res?.error?.message ||
      fallback
    );
  }

  private loadMyProfile(): void {
    this.isLoadingProfile = true;
    this.profileService.getMyProfile().subscribe({
      next: (res) => {
        this.isLoadingProfile = false;
        if (res?.isSuccess && res.data) {
          this.profile = res.data;
        } else {
          this.toastService.error(
            this.errorMessage(res, 'Failed to load profile.'),
          );
        }
      },
      error: (err) => {
        this.isLoadingProfile = false;
        this.toastService.error(this.errorMessage(err, 'Failed to load profile.'));
      },
    });
  }

  isProfileInvalid(controlName: string): boolean {
    const control = this.profileForm.get(controlName);
    return !!(control && control.invalid && control.touched);
  }

  startEditProfile(): void {
    if (!this.profile) return;
    this.profileForm.reset({
      firstName: this.profile.firstName,
      lastName: this.profile.lastName,
      phoneNumber: this.profile.phoneNumber,
      address: this.profile.address ?? '',
    });
    this.isEditingProfile = true;
  }

  cancelEditProfile(): void {
    this.isEditingProfile = false;
  }

  saveProfile(): void {
    if (this.profileForm.invalid) {
      this.profileForm.markAllAsTouched();
      return;
    }
    const v = this.profileForm.getRawValue();
    this.isSavingProfile = true;
    this.profileService
      .updateMyProfile({
        firstName: (v.firstName ?? '').trim(),
        lastName: (v.lastName ?? '').trim(),
        phoneNumber: (v.phoneNumber ?? '').trim(),
        address: v.address?.trim() || null,
      })
      .subscribe({
        next: (res) => {
          this.isSavingProfile = false;
          if (!res?.isSuccess || !res.data) {
            this.toastService.error(
              this.errorMessage(res, 'Profile was not updated.'),
            );
            return;
          }
          this.profile = res.data;
          this.isEditingProfile = false;
          this.syncStoredUserName(res.data.fullName);
          this.toastService.success('Profile updated successfully.');
        },
        error: (err) => {
          this.isSavingProfile = false;
          this.toastService.error(
            this.errorMessage(err, 'Profile was not updated.'),
          );
        },
      });
  }

  /** Keep the name shown elsewhere in the app in step with the saved profile. */
  private syncStoredUserName(fullName: string): void {
    try {
      const stored = JSON.parse(localStorage.getItem('currentUser') || '{}');
      if (stored?.userLoginInfo) {
        stored.userLoginInfo.userName = fullName;
        localStorage.setItem('currentUser', JSON.stringify(stored));
        localStorage.setItem('userLoginInfo', JSON.stringify(stored));
        this.authService.setCurrentUser(stored);
        this.currentUser = stored;
      }
    } catch {
      // stored user is not JSON; leave it as is
    }
  }

  resetPasswordForm(): void {
    this.changePasswordForm.reset({
      currentPassword: '',
      newPassword: '',
      confirmPassword: '',
    });
    this.showPassword = { current: false, new: false, confirm: false };
  }

  submitChangePassword(): void {
    if (this.changePasswordForm.invalid || this.passwordMismatch) {
      this.changePasswordForm.markAllAsTouched();
      return;
    }
    const v = this.changePasswordForm.getRawValue();
    if (v.newPassword !== v.confirmPassword) {
      this.changePasswordForm.get('confirmPassword')?.markAsTouched();
      return;
    }
    if (v.newPassword === v.currentPassword) {
      this.toastService.warn(
        'New password must be different from the current password.',
      );
      return;
    }

    this.isChangingPassword = true;
    this.profileService
      .changeMyPassword({
        currentPassword: v.currentPassword ?? '',
        newPassword: v.newPassword ?? '',
        confirmPassword: v.confirmPassword ?? '',
      })
      .subscribe({
        next: (res) => {
          this.isChangingPassword = false;
          if (!res?.isSuccess) {
            this.toastService.error(
              this.errorMessage(res, 'Password was not changed.'),
            );
            return;
          }
          this.resetPasswordForm();
          this.toastService.success('Password changed successfully.');
        },
        error: (err) => {
          this.isChangingPassword = false;
          this.toastService.error(
            this.errorMessage(err, 'Password was not changed.'),
          );
        },
      });
  }

  isInvalid(controlName: string): boolean {
    const control = this.changePasswordForm.get(controlName);
    return !!(control && control.invalid && control.touched);
  }

  isInvalidTransferRole(controlName: string): boolean {
    const control = this.transferRoleForm.get(controlName);
    return !!(control && control.invalid && (control.dirty || control.touched));
  }

  updateProfile(): void {
    this.router.navigate([`/tenant/edit`], { state: { id: this.tenantId } });
    this.userProfileDialog = false;
  }
  studentId: string | null = null;
  updateStudentProfile(): void {
    this.studentId = this.currentUser?.userLoginInfo?.studentId || null;
    this.router.navigate(
      [`/application/update-student-info/${this.studentId}`],
      {
        state: { id: this.studentId },
      },
    );
    this.userProfileDialog = false;
  }
}
