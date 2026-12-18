/*
  Adds EffectiveDate column to tb_sch_Admissions if it does not already exist.
  Safe to run more than once.
*/
IF COL_LENGTH(N'dbo.tb_sch_Admissions', N'EffectiveDate') IS NULL
BEGIN
    ALTER TABLE dbo.tb_sch_Admissions
    ADD EffectiveDate datetime2 NULL;
END
