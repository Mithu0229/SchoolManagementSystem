# Student life cycle test report (2026-12-11)

Tested on your computer: local database `PersonalImpDBV3`, a separate test copy of the app (API port 5016, web port 4300).
SMS, email and the remote attendance database were blocked during the test. Nothing is committed to git.

## Life cycle result (after the fixes)

| Step | Result |
|---|---|
| Register new student from login page | Pass |
| Admin sees the student and activates the account | Pass |
| Admission (monthly bills created) | Pass |
| Fee collection and money receipt | Pass |
| Exam mark entry | Pass |
| Student login with Student Code; dashboard, result | Pass |
| Student edits profile and photo | Pass (sent to the API directly) |
| Delete student; login blocked after delete | Pass (throwaway student, through the API; the student list has no Delete button) |

## Problems found and fixed

### "Success" message although nothing was saved
1. **Multi-month fee collection lost payments.** The save ran only after the SMS. If the SMS failed, the screen said "Successfully paid bills" and the database had 0. Now the payment is saved first.
2. **50 save/delete actions on 19 screens** showed success without checking the API result. They now show the error message. New shared check: `ClientApp/src/app/core/utils/api-failed.ts`.
3. **18 delete handlers** returned success even when the delete failed.
4. **Admission without a Teacher/Section/Shift/Group never saved**, but the screen said "Admission Created". Fixed (same fix for Fee Template).

### Student life cycle
5. Online registration saved no Tenant, so admin could not edit or delete the student. Tenant now comes from the selected class.
6. A second student with the same name could not register. The login email now gets a number (`Name2@gmail.com`).
7. Registration failure sent the user to the login page and lost the form. It now stays, and the success message shows the Student Code.
8. Activation with "Send SMS" reported failure when only the SMS failed. It now says saved, SMS not sent.
9. Blank Voucher No gave an empty voucher and no receipt.
10. Result sheet counted Half-Yearly marks again as Yearly Exam.
11. Student profile crashed when the admission had no teacher.
12. Deleted student could still log in.
13. Profile save failure was silent.
14. Exam components were duplicated again and again.

### Security
15. Student account endpoints (read, update, delete, set password) worked without login. Now login is required; only registration is public.
16. Registration accepted any file type as photo. Now only jpg/jpeg/png, max 5 MB.

### Small
Photo preview used a fixed `localhost:5015` address; wrong placeholder on Local Guardian Email; wrong "sitemap" error text.

## Found but NOT fixed (need your decision)

1. **Serious:** `UserController` (list, save, update, delete users) works without login. Anyone who can reach the API can create a user.
2. Student endpoints need login but not an admin role, so a student account can still call them.
3. Admission creates 13 monthly bills for a 12-month session (the session date is saved shifted by time zone).
4. A student can have only one admission per branch, so "Add Admission" cannot be used for next year's class.
5. From reading the code, not tested: "Update Bill" resets the collected amount to 0.
6. Old data: students registered before this fix have no Tenant. Script below (not run).
7. Old duplicate rows in `tb_sch_ExamComponents` are still there.

```sql
-- Only if all old students belong to your one tenant
UPDATE tb_sl_StudentInfo SET TenantId='B37B7F0B-318C-439C-B793-CABC71D3D387' WHERE TenantId IS NULL;
UPDATE tb_gs_Users SET TenantId='B37B7F0B-318C-439C-B793-CABC71D3D387' WHERE TenantId IS NULL AND UserType=4;
```

## Not tested
Single bill "Update Bill", bKash payment, Excel import, admit card, attendance, accounting reports, real SMS/email delivery, and most master screens one by one (they got the same error check as the screens that were tested).

## Test data left in your local database
- `20261211063722` Test Lifecycle Student: admission, 13 bills, 1000 collected, 3 marks.
- `20261211063245` Test Lifecycle Student: first try, no Tenant.
- `Test Delete Student`: already deleted.
- Their photos are not in your project's `wwwroot`, so images show empty.
- Backup taken before the test: `C:\Program Files\Microsoft SQL Server\MSSQL16.SQLEXPRESS\MSSQL\Backup\PersonalImpDBV3_before_test.bak`

## Changed files

- `ClientApp/src/app/modules/dashboard/student-dashboard/tabs/dashboard-tab/dashboard-tab.component.ts`
- `ClientApp/src/app/modules/plot/plot-crud.base.ts`
- `ClientApp/src/app/modules/school/components/academic-class/academic-class.component.ts`
- `ClientApp/src/app/modules/school/components/academic-session/academic-session.component.ts`
- `ClientApp/src/app/modules/school/components/admission/admission.component.ts`
- `ClientApp/src/app/modules/school/components/branch/branch.component.ts`
- `ClientApp/src/app/modules/school/components/fee-collection/fee-collection.component.ts`
- `ClientApp/src/app/modules/school/components/fee-head/fee-head.component.ts`
- `ClientApp/src/app/modules/school/components/fee-template/fee-template.component.ts`
- `ClientApp/src/app/modules/school/components/financial-year/financial-year.component.ts`
- `ClientApp/src/app/modules/school/components/grading-scale/grading-scale.component.ts`
- `ClientApp/src/app/modules/school/components/institute/institute.component.ts`
- `ClientApp/src/app/modules/school/components/multi-month-bill-collection/multi-month-bill-collection.component.ts`
- `ClientApp/src/app/modules/school/components/section/section.component.ts`
- `ClientApp/src/app/modules/school/components/shift/shift.component.ts`
- `ClientApp/src/app/modules/school/components/student-fee-ledger/student-fee-ledger.component.ts`
- `ClientApp/src/app/modules/school/components/student-group/student-group.component.ts`
- `ClientApp/src/app/modules/school/components/student-list/student-list.component.ts`
- `ClientApp/src/app/modules/school/components/student/student.component.ts`
- `ClientApp/src/app/modules/school/components/subject/subject.component.ts`
- `ClientApp/src/app/modules/school/components/teacher/teacher.component.ts`
- `ClientApp/src/app/modules/student-application/create-student-application/student-application.component.html`
- `ClientApp/src/app/modules/student-application/create-student-application/student-application.component.ts`
- `ClientApp/src/app/modules/student-application/edit-student-application/edit-student-application.component.ts`
- `ClientApp/src/app/modules/student-application/update-student-info/update-student-info.component.ts`
- `SchoolManagementSystem.API/Controllers/StudentInfoController.cs`
- `SchoolManagementSystem.Application/GS/Sitemaps/Handlers/CommandHandlers/DeleteSitemapCommandHandler.cs`
- `SchoolManagementSystem.Application/School/AcademicClasses/Handlers/CommandHandlers/DeleteAcademicClassCommandHandler.cs`
- `SchoolManagementSystem.Application/School/AcademicSessions/Handlers/CommandHandlers/DeleteAcademicSessionCommandHandler.cs`
- `SchoolManagementSystem.Application/School/Admissions/Handlers/CommandHandlers/DeleteAdmissionCommandHandler.cs`
- `SchoolManagementSystem.Application/School/Admissions/Handlers/CommandHandlers/InsertAdmissionCommandHandler.cs`
- `SchoolManagementSystem.Application/School/Admissions/Handlers/CommandHandlers/UpdateAdmissionCommandHandler.cs`
- `SchoolManagementSystem.Application/School/Admissions/Models/AdmissionRequest.cs`
- `SchoolManagementSystem.Application/School/AttendanceDevices/Handlers/CommandHandlers/DeleteAttendanceDeviceCommandHandler.cs`
- `SchoolManagementSystem.Application/School/BillMasters/Handlers/CommandHandlers/DeleteBillMasterCommandHandler.cs`
- `SchoolManagementSystem.Application/School/BillMasters/Handlers/CommandHandlers/MultiMonthBillCollectionCommandHandler.cs`
- `SchoolManagementSystem.Application/School/Branches/Handlers/CommandHandlers/DeleteBranchCommandHandler.cs`
- `SchoolManagementSystem.Application/School/ExamMarks/Handlers/ExamMarkHandlers.cs`
- `SchoolManagementSystem.Application/School/FeeCollections/Handlers/CommandHandlers/DeleteFeeCollectionCommandHandler.cs`
- `SchoolManagementSystem.Application/School/FeeHeads/Handlers/CommandHandlers/DeleteFeeHeadCommandHandler.cs`
- `SchoolManagementSystem.Application/School/FeeTemplates/Handlers/CommandHandlers/DeleteFeeTemplateCommandHandler.cs`
- `SchoolManagementSystem.Application/School/FeeTemplates/Handlers/CommandHandlers/InsertFeeTemplateCommandHandler.cs`
- `SchoolManagementSystem.Application/School/FeeTemplates/Handlers/CommandHandlers/UpdateFeeTemplateCommandHandler.cs`
- `SchoolManagementSystem.Application/School/FeeTemplates/Models/FeeTemplateRequest.cs`
- `SchoolManagementSystem.Application/School/FinancialYears/Handlers/CommandHandlers/DeleteFinancialYearCommandHandler.cs`
- `SchoolManagementSystem.Application/School/Institutes/Handlers/CommandHandlers/DeleteInstituteCommandHandler.cs`
- `SchoolManagementSystem.Application/School/SchoolStudents/Handlers/CommandHandlers/DeleteStudentCommandHandler.cs`
- `SchoolManagementSystem.Application/School/Sections/Handlers/CommandHandlers/DeleteSectionCommandHandler.cs`
- `SchoolManagementSystem.Application/School/Shifts/Handlers/CommandHandlers/DeleteShiftCommandHandler.cs`
- `SchoolManagementSystem.Application/School/StudentFeeLedgers/Handlers/CommandHandlers/DeleteStudentFeeLedgerCommandHandler.cs`
- `SchoolManagementSystem.Application/School/StudentGroups/Handlers/CommandHandlers/DeleteStudentGroupCommandHandler.cs`
- `SchoolManagementSystem.Application/School/Students/Handlers/CommandHandlers/DeleteStudentInfoCommandHandler.cs`
- `SchoolManagementSystem.Application/School/Students/Handlers/CommandHandlers/InsertStudentInfoCommandHandler.cs`
- `SchoolManagementSystem.Application/School/Students/Handlers/CommandHandlers/UpdateStudentUserCommandHandler.cs`
- `SchoolManagementSystem.Application/School/Students/Handlers/QueryHandlers/GetStudentInfoByIdQueryHandler.cs`
- `SchoolManagementSystem.Application/School/Teachers/Handlers/CommandHandlers/DeleteTeacherCommandHandler.cs`
- `ClientApp/src/app/core/utils/api-failed.ts`
