# School ERP Data Dictionary

## Module: Academics & Exams
### Table: Activity
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| ActivityID | int | NULL | |
| ActivityName | nvarchar | 255 | |
| ActivityValue | float | NULL | |
| ActivityGroup | nvarchar | 255 | |
| ActGroupID | int | NULL | |
| ActivityRemarks | nvarchar | 255 | |
| LoginName | nvarchar | 255 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| SendSMS | int | NULL | |
| SendEMail | int | NULL | |
| DbID | int | NULL | |

### Table: ActivityGroup
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| ActGroupID | int | NULL | |
| ActGroupName | nvarchar | 255 | |
| IsReflectedInReportCArd | int | NULL | |
| ActGroupReportCard | nvarchar | 255 | |
| ActGroupMotive | nvarchar | 255 | |
| ActCode | nvarchar | 255 | |
| GradeType | nvarchar | 255 | |
| LoginName | nvarchar | 255 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| Clss | nchar | 255 | |
| ActSn | int | NULL | |
| ActClss | nvarchar | 255 | |
| ActSession | nvarchar | 255 | |
| DbID | int | NULL | |

### Table: ConfigExam
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| ConExamID | int | NULL | |
| SSession | nvarchar | 255 | |
| Clss | nvarchar | 255 | |
| ExamFor | nvarchar | 255 | |
| ExamFrom | nvarchar | 255 | |
| MarksType | nvarchar | 255 | |
| LoginName | nvarchar | 255 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| SubID | int | NULL | |
| Weightage | float | NULL | |
| DbID | int | NULL | |

### Table: ExamField
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| tClass | nvarchar | 100 | |
| AcaSession | nvarchar | 100 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| LoginName | nvarchar | 100 | |
| tOrder | int | NULL | |
| ExamID | int | NULL | |
| HeadName | nvarchar | 100 | |
| HeadVal | float | NULL | |
| ForExam | nvarchar | 100 | |
| Weightage | float | NULL | |
| cTerminal | nvarchar | 100 | |
| DbID | int | NULL | |

### Table: ExamSub
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| ExamSubAutoID | int | NULL | |
| ExamSubID | int | NULL | |
| ExamName | nvarchar | 50 | |
| Clss | nvarchar | 50 | |
| Ssession | nvarchar | 255 | |
| SubID | int | NULL | |
| UseInExamTotal | int | NULL | |
| FullMarks | float | NULL | |
| PassMarks | float | NULL | |
| DOEvalutionTo | float | NULL | |
| DOEvalutionFrom | float | NULL | |
| LoginName | nvarchar | 255 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| SubExamMarksDirty | int | NULL | |
| SubExamMarksLocked | int | NULL | |
| SubCode | nvarchar | 4 | |
| RoundMarks | int | NULL | |
| Best | int | NULL | |
| DbID | int | NULL | |

### Table: ExamTimetable
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| ExamTTID | int | NULL | |
| ExamName | nvarchar | 50 | |
| SubName | nvarchar | -1 | |
| Clss | nvarchar | 50 | |
| ExamDateTime | datetime | NULL | |
| AcaSession | nvarchar | 50 | |
| LoginName | nvarchar | 255 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |

### Table: HeadMarks
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| MkID | int | NULL | |
| ExamID | int | NULL | |
| HeadName | nvarchar | 100 | |
| HeadVal | float | NULL | |
| Weightage | float | NULL | |
| ManualWeightage | int | NULL | |
| HeadRemark | nvarchar | 100 | |
| RegNum | bigint | NULL | |
| Dormant | int | NULL | |
| cTerminal | nvarchar | 100 | |
| ModTime | float | NULL | |
| LoginName | nvarchar | 100 | |
| UniReg | int | NULL | |
| DbID | int | NULL | |

### Table: Heads
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| Head | nvarchar | 100 | |
| Dormant | int | NULL | |
| LoginName | nvarchar | 100 | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 100 | |
| AutoID | int | NULL | |
| DbID | int | NULL | |

### Table: Homework
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| H_ID | int | NULL | |
| H_Title | nvarchar | 50 | |
| H_Subject | nvarchar | 50 | |
| H_Class | nvarchar | 50 | |
| TeachID | int | NULL | |
| H_Image | image | 2147483647 | |
| H_Text | nvarchar | -1 | |
| H_Date | datetime | NULL | |
| FileName | nvarchar | -1 | |
| Status_P | int | NULL | |
| Status_S | int | NULL | |
| HorA | int | NULL | |
| Dormant | int | NULL | |
| LoginName | nvarchar | 50 | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| Selected | int | NULL | |
| DbID | int | NULL | |

### Table: Marks
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| MkAutoID | int | NULL | |
| MkID | int | NULL | |
| TotalMarks | float | NULL | |
| TotalMarksCalc | float | NULL | |
| GradesVal | float | NULL | |
| RegNum | bigint | NULL | |
| StdGrades | nvarchar | 50 | |
| LoginName | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| UniReg | int | NULL | |
| ScaleUpGrade | nvarchar | 255 | |
| Percentile | float | NULL | |
| FMarks | float | NULL | |
| PassMarks | float | NULL | |
| ExamID | int | NULL | |
| ManualGrade | int | NULL | |
| ManualFMark | int | NULL | |
| Remark | nvarchar | 100 | |
| CompStdGrades | nvarchar | 100 | |
| ManualTotalMarksCalc | int | NULL | |
| CompTotalMarksCalc | float | NULL | |
| GradePoint | float | NULL | |
| DbID | int | NULL | |

### Table: PublishReportCard
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| ExamName | nvarchar | 50 | |
| AcaSession | nvarchar | 50 | |
| PublishDate | float | NULL | |
| Clss | nvarchar | 50 | |
| FeeDate | float | NULL | |
| LoginName | nvarchar | 50 | |
| ModTime | float | NULL | |
| Dormant | int | NULL | |
| cTerminal | nvarchar | 50 | |
| AllowedDues | float | NULL | |

### Table: ReportCard
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| RcName | nvarchar | 255 | |
| RcValue | nvarchar | -1 | |
| RcSession | nvarchar | 255 | |
| RcClass | nvarchar | 255 | |
| RcExam | nvarchar | 255 | |
| RcType | nvarchar | 255 | |
| LoginName | nvarchar | 255 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| dBID | int | NULL | |

### Table: StdSub
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| SessionA | nvarchar | 255 | |
| SubID | int | NULL | |
| clss | nvarchar | 50 | |
| RegNum | bigint | NULL | |
| LoginName | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| dBID | int | NULL | |
| UniReg | int | NULL | |
| AddinTotal | int | NULL | |

### Table: Subjects
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| SubID | int | NULL | |
| Dormant | int | NULL | |
| LoginName | nvarchar | 255 | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| dBID | int | NULL | |
| SubName | nvarchar | 100 | |
| SubCode | nvarchar | 100 | |
| AutoID | int | NULL | |

### Table: SubjectsRel
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| SubRelID | int | NULL | |
| SubID | int | NULL | |
| Clss | nvarchar | 50 | |
| AcaSession | nvarchar | 255 | |
| ExamName | nvarchar | 255 | |
| MarksPro | float | NULL | |
| Dormant | int | NULL | |
| LoginName | nvarchar | 50 | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| SubSubID | int | NULL | |
| DbID | int | NULL | |

### Table: Syllabus
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| SylabID | int | NULL | |
| SubName | nvarchar | 50 | |
| Clss | nvarchar | 50 | |
| TeachID | int | NULL | |
| Description | nvarchar | -1 | |
| DateOfPublish | datetime | NULL | |
| LoginName | nvarchar | -1 | |
| ModTime | float | NULL | |
| FileName | nvarchar | -1 | |
| AcaSession | nvarchar | 50 | |
| DbID | int | NULL | |

### Table: Test
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| TestID | int | NULL | |
| TestName | nvarchar | 50 | |
| Duration | int | NULL | |
| OpenDate | date | NULL | |
| OpenTime | datetime | NULL | |
| CloseTime | datetime | NULL | |
| Status | nvarchar | 50 | |
| Clss | nvarchar | 50 | |
| TeachID | int | NULL | |
| SubID | int | NULL | |
| Dormant | int | NULL | |
| LoginName | nvarchar | 50 | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| DbID | int | NULL | |

### Table: TestSet
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| TestSetID | int | NULL | |
| TestID | int | NULL | |
| QuestionID | int | NULL | |
| Option1 | nvarchar | 50 | |
| Option2 | nvarchar | 50 | |
| Option3 | nvarchar | 50 | |
| OrderNo | int | NULL | |
| MaxMarks | float | NULL | |
| Status | nvarchar | 50 | |
| Dormant | int | NULL | |
| LoginName | nvarchar | 50 | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| DbID | int | NULL | |

## Module: Configuration & Setup
### Table: AcaSession
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| SSDID | int | NULL | |
| SessionName | nvarchar | 50 | |
| SessionStartDate | float | NULL | |
| SessionEndDate | float | NULL | |
| Dormant | int | NULL | |
| LoginName | nvarchar | 50 | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| DbID | int | NULL | |

### Table: Misc
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| MiscID | int | NULL | |
| SchRegNum | nvarchar | 255 | |
| SchName | nvarchar | 255 | |
| SchAddress | nvarchar | 255 | |
| SchMotto | nvarchar | 255 | |
| SchPhone | nvarchar | 255 | |
| PcpName | nvarchar | 255 | |
| PcpPhone | nvarchar | 255 | |
| EMedium | nvarchar | 255 | |
| Curriculum | nvarchar | 255 | |
| BoardAffiliationno | nvarchar | 255 | |
| AcaSession | nvarchar | 255 | |
| EMail | nvarchar | 255 | |
| WebSite | nvarchar | 255 | |
| RegMode | int | NULL | |
| LoginName | nvarchar | -1 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| SessionStartDate | float | NULL | |
| Version | nvarchar | 255 | |
| Senderemail | nvarchar | -1 | |
| SenderPassword | nvarchar | -1 | |
| SMTPClient | nvarchar | -1 | |
| SMTPPort | nvarchar | 50 | |
| SMSSenderID | nvarchar | 50 | |
| SMSUserName | nvarchar | 50 | |
| SMSPassword | nvarchar | -1 | |
| API | nvarchar | -1 | |
| AppBankCh | int | NULL | |
| BankChCaption | nvarchar | 50 | |
| BankCh | float | NULL | |
| IsRoundOff | int | NULL | |
| smsBal | nvarchar | -1 | |
| EditLateFee | int | NULL | |
| Limit | float | NULL | |
| SchoolCode | nvarchar | -1 | |
| CustomAPI | nvarchar | -1 | |
| Subjects | nvarchar | -1 | |
| TemplateID | nvarchar | -1 | |
| BookNoLimit | int | NULL | |
| DbID | int | NULL | |
| ChqClearance | int | NULL | |
| RecRowDelete | int | NULL | |
| RecSMS | int | NULL | |
| MaxSMS | int | NULL | |
| Tx_Remarks | nvarchar | -1 | |
| BothFee | int | NULL | |
| UDISENo | nvarchar | -1 | |
| ProListType | int | NULL | |
| EditFeeCategory | int | NULL | |
| TcNoSesssion | int | NULL | |
| PgSecret | nvarchar | -1 | |
| PgKey | nvarchar | -1 | |
| Pg | nvarchar | -1 | |
| TransportSession | int | NULL | |
| TCFee | float | NULL | |
| GeoLocation | nvarchar | 255 | |
| EncryptionKey | nvarchar | -1 | |
| DecryptionKey | nvarchar | -1 | |
| ResponseHashKey | nvarchar | -1 | |

### Table: RoutineSetup
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| RoutinID | int | NULL | |
| RoutinName | nvarchar | 50 | |
| Periods | int | NULL | |
| MaxPerTech | nvarchar | -1 | |
| Active | int | NULL | |
| Dormant | int | NULL | |
| Terminal | nvarchar | 50 | |
| ModTime | float | NULL | |
| LoginName | nvarchar | -1 | |
| DbID | int | NULL | |

### Table: Setup
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| SetupID | int | NULL | |
| ClssName | nvarchar | 50 | |
| SubID | int | NULL | |
| TeachID | int | NULL | |
| WeekPeriod | int | NULL | |
| IsClassTeacher | int | NULL | |
| Dormant | int | NULL | |
| LoginName | nvarchar | -1 | |
| ModTime | float | NULL | |
| Terminal | nvarchar | 50 | |
| DbID | int | NULL | |

## Module: Finance & Accounting
### Table: Accounts
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| Acc_ID | int | NULL | |
| Acc_Name | nvarchar | 250 | |
| Acc_Type | nvarchar | 50 | |
| Acc_Desc | nvarchar | -1 | |
| Dormant | int | NULL | |
| LoginName | nvarchar | 50 | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| DbID | int | NULL | |

### Table: Bank
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| BankName | nvarchar | 255 | |
| Branch | nvarchar | 50 | |
| IFSC | nvarchar | 50 | |
| Address | nvarchar | 255 | |
| State | nvarchar | 50 | |
| MICRNo | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 50 | |
| LoginName | nvarchar | 50 | |

### Table: Bills
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| BillNo | int | NULL | |
| FeeDate | int | NULL | |
| AcaSession | nvarchar | -1 | |
| BillXML | nvarchar | -1 | |
| BillDate | float | NULL | |
| UniReg | int | NULL | |
| LoginName | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | -1 | |
| DbID | int | NULL | |

### Table: ChqDrafts
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| ChequeID | int | NULL | |
| RecDate | float | NULL | |
| RecNo | int | NULL | |
| UniReg | int | NULL | |
| IssuedBy | nvarchar | -1 | |
| Dated | float | NULL | |
| Amount | float | NULL | |
| ChequeNo | nvarchar | -1 | |
| Deposited | int | NULL | |
| DepositedIN | nvarchar | -1 | |
| Bounced | int | NULL | |
| LoginName | nvarchar | 255 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| AcaSession | nvarchar | -1 | |
| ECS | int | NULL | |
| DbID | int | NULL | |

### Table: ConLateFee
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| FeeDate | int | NULL | |
| Date | int | NULL | |
| Amount | float | NULL | |
| Clss | nvarchar | 50 | |
| StdCategory | nvarchar | 50 | |
| AcaSession | nvarchar | 50 | |
| LoginName | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | -1 | |
| DbID | int | NULL | |

### Table: ConLateFeeTransport
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| ForMonth | int | NULL | |
| Date | int | NULL | |
| Amount | float | NULL | |
| Clss | nvarchar | 50 | |
| StdCategory | nvarchar | 50 | |
| AcaSession | nvarchar | 50 | |
| LoginName | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | -1 | |
| DbID | int | NULL | |
| FeeDate | int | NULL | |

### Table: FeeCaption
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| CaptionID | int | NULL | |
| Caption | nvarchar | 50 | |
| Duration | nvarchar | 50 | |
| Type | nvarchar | -1 | |
| LoginName | nvarchar | -1 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| Terminal | nvarchar | -1 | |
| GenFeeCaption | int | NULL | |
| DisablePartial | int | NULL | |
| DbID | int | NULL | |

### Table: FeeCategory
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| FeeCategory | nvarchar | 255 | |
| LoginName | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | -1 | |
| DbID | int | NULL | |

### Table: FeeDuesSMSDates
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| FDSDId | int | NULL | |
| ForMonth | int | NULL | |
| TextToSend | nvarchar | -1 | |
| Status | int | NULL | |
| ForClass | nvarchar | -1 | |
| DueCheckDate | float | NULL | |
| TimeOfDueCheck | float | NULL | |
| StdCategory | nvarchar | 255 | |
| FeeCaption | nvarchar | -1 | |
| SessionName | nvarchar | 50 | |
| dBID | int | NULL | |
| LoginName | nvarchar | 255 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | -1 | |

### Table: FeeSetup
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| clsFeeId | int | NULL | |
| FeeNo | int | NULL | |
| FeeName | nvarchar | -1 | |
| FeeDate | int | NULL | |
| Caption | nvarchar | 50 | |
| Amount | float | NULL | |
| PayByDate | float | NULL | |
| Clss | nvarchar | 50 | |
| StdCategory | nvarchar | 50 | |
| AcaSession | nvarchar | 50 | |
| COrder | int | NULL | |
| LoginName | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | -1 | |
| DbID | int | NULL | |

### Table: Installment
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| instID | int | NULL | |
| InstallmentName | nvarchar | -1 | |
| fromPeriod | float | NULL | |
| toPeriod | float | NULL | |
| Clss | nvarchar | 50 | |
| AcaSession | nvarchar | 50 | |
| StdCategory | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| LoginName | nvarchar | 50 | |
| cTerminl | nvarchar | 50 | |
| DbID | int | NULL | |

### Table: PaidAt
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| PaidAt | nvarchar | -1 | |
| Description | nvarchar | -1 | |
| LoginName | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | -1 | |
| DbID | int | NULL | |

### Table: Pay_Head
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| Pay_Head_ID | int | NULL | |
| Pay_Head_Name | nvarchar | 50 | |
| Head_Desc | nvarchar | -1 | |
| Dormant | int | NULL | |
| LoginName | nvarchar | 50 | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| DbID | int | NULL | |

### Table: Payments
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| Pay_ID | int | NULL | |
| Pay_Date | float | NULL | |
| Acc_ID | int | NULL | |
| Pay_Head_ID | int | NULL | |
| Pay_Head | nvarchar | 50 | |
| Amount | float | NULL | |
| Nurration | nvarchar | -1 | |
| Dormant | int | NULL | |
| LoginName | nvarchar | 50 | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| PayMode | nvarchar | 50 | |
| DbID | int | NULL | |

### Table: Receipt
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| RecNo | int | NULL | |
| Unireg | int | NULL | |
| FeeDate | float | NULL | |
| RecDate | float | NULL | |
| AmountPayable | float | NULL | |
| AmountPaid | float | NULL | |
| PaymentMode | nvarchar | 50 | |
| Remarks | nvarchar | 255 | |
| PaidAt | nvarchar | 50 | |
| FeeHeading | nvarchar | 50 | |
| BillNo | nvarchar | 50 | |
| AcaSession | nvarchar | 50 | |
| LoginName | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 50 | |
| sName | nvarchar | 50 | |
| CounterNo | int | NULL | |
| TxNo | nvarchar | 255 | |
| GUID | uniqueidentifier | NULL | |
| RegNumber | bigint | NULL | |
| TxStatus | nvarchar | 50 | |
| paytmorderid | nvarchar | 50 | |
| paytmorderstatus | nvarchar | 50 | |
| paytmItemID | nvarchar | 50 | |
| DOCancel | float | NULL | |
| AccountNo | nvarchar | 255 | |
| DbID | int | NULL | |
| RecID | int | NULL | |

### Table: ReceiptDtls
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| SlNo | int | NULL | |
| RecNo | int | NULL | |
| UniReg | int | NULL | |
| FeeDate | float | NULL | |
| Caption | nvarchar | 50 | |
| Amount | float | NULL | |
| AcaSession | nvarchar | 50 | |
| LoginName | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 50 | |
| WChrgID | int | NULL | |
| TxNo | nvarchar | 255 | |
| GUID | uniqueidentifier | NULL | |
| IsBankCh | int | NULL | |
| Payable | float | NULL | |
| DbID | int | NULL | |
| RecID | int | NULL | |

### Table: Reg_Fee_Setup
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| RFSID | int | NULL | |
| Caption | nvarchar | 50 | |
| Amount | nvarchar | 50 | |
| AcaSession | nvarchar | 50 | |
| StdCategory | nvarchar | 50 | |
| Clss | nvarchar | 50 | |
| COrder | int | NULL | |
| FromDate | float | NULL | |
| ToDate | float | NULL | |
| LoginName | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 50 | |
| DbID | int | NULL | |

### Table: TxDetails
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| TxNo | nvarchar | -1 | |
| FeeDate | float | NULL | |
| DOP | float | NULL | |
| UniReg | int | NULL | |
| FeeHeading | nvarchar | -1 | |
| InstAmt | float | NULL | |
| PreDues | float | NULL | |
| LateFee | float | NULL | |
| MobNo | nvarchar | -1 | |
| email | nvarchar | -1 | |
| Total | float | NULL | |
| Status | int | NULL | |
| PaymentID | nvarchar | -1 | |
| TransRefID | nvarchar | -1 | |
| CheckDate | float | NULL | |
| Hash | nvarchar | -1 | |
| DbID | int | NULL | |

### Table: WaveorCharge
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| WChrgID | int | NULL | |
| FeeDate | int | NULL | |
| Caption | nvarchar | 50 | |
| Amount | float | NULL | |
| UniReg | int | NULL | |
| AcaSession | nvarchar | -1 | |
| LoginName | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | -1 | |
| DbID | int | NULL | |

## Module: HR & Admin
### Table: LoginDetails
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| LoginID | int | NULL | |
| LoginName | nvarchar | 255 | |
| LoginPassword | nvarchar | 255 | |
| LoginLevel | int | NULL | |
| SpecialDetail | nvarchar | 255 | |
| LoginExpiry | float | NULL | |
| HintQuestion | nvarchar | 255 | |
| HintAnswer | nvarchar | 255 | |
| EMail | nvarchar | 255 | |
| Dormant | int | NULL | |
| LoginNameCh | nvarchar | 50 | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| TeachID | int | NULL | |
| Permissions | nvarchar | -1 | |
| Photo | image | 2147483647 | |
| RegMobile | nvarchar | 50 | |
| Token | nvarchar | -1 | |
| UPMID | nvarchar | 50 | |
| DbID | int | NULL | |
| IsPrincipal | int | NULL | |

### Table: Permissions
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| PermID | int | NULL | |
| RoleID | int | NULL | |
| LoginID | int | NULL | |
| ReadOrWrite | int | NULL | |
| LoginName | nvarchar | 255 | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 100 | |
| Dormant | int | NULL | |
| DbID | int | NULL | |

### Table: Roles
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| RoleID | int | NULL | |
| RoleName | nvarchar | 255 | |
| AssoForm | nvarchar | 255 | |
| RoleDescription | nvarchar | 255 | |
| Dormant | int | NULL | |
| LoginName | nvarchar | 255 | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| DbID | int | NULL | |

### Table: Substitution
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoId | int | NULL | |
| SubsID | int | NULL | |
| RoutinID | int | NULL | |
| TeachID | int | NULL | |
| Day | int | NULL | |
| Period | int | NULL | |
| SubsDate | float | NULL | |
| SubsType | int | NULL | |
| Dormant | int | NULL | |
| LoginName | nvarchar | 50 | |
| ModTime | float | NULL | |
| Terminal | nvarchar | 50 | |
| DbID | int | NULL | |

### Table: TeachUserRel
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| TeachID | int | NULL | |
| LoginID | int | NULL | |
| Dormant | int | NULL | |
| LoginName | nvarchar | 255 | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| DbID | int | NULL | |

### Table: Teacher
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| TeachID | int | NULL | |
| tName | nvarchar | 100 | |
| Sex | int | NULL | |
| tAge | float | NULL | |
| tAddress | nvarchar | 100 | |
| tTelephone | nvarchar | 100 | |
| tQualification | nvarchar | 100 | |
| Proficiency | nvarchar | 100 | |
| email | nvarchar | 100 | |
| LoginName | nvarchar | 100 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 100 | |
| AutoID | int | NULL | |
| DOA | float | NULL | |
| DOJ | float | NULL | |
| AdhaarNo | nvarchar | 50 | |
| Photo | image | 2147483647 | |
| Designation | nvarchar | 50 | |
| BGroup | nvarchar | -1 | |
| DbID | int | NULL | |

## Module: Infrastructure & Inventory
### Table: GatePass
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| GPID | int | NULL | |
| UniReg | int | NULL | |
| IssueDateTime | datetime | NULL | |
| Attender | nvarchar | -1 | |
| Relation | nvarchar | 50 | |
| Photo | image | 2147483647 | |
| IssuedBy | int | NULL | |
| Dormant | int | NULL | |
| LoginName | nvarchar | 50 | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| DbID | int | NULL | |
| IsSeen | int | NULL | |

### Table: Hostel
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoId | int | NULL | |
| Unireg | int | NULL | |
| FeeDate | int | NULL | |
| AcaSession | nvarchar | 50 | |
| Status | int | NULL | |
| LoginName | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | -1 | |
| DbID | int | NULL | |

### Table: Item
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| ItemID | int | NULL | |
| ItemCode | nvarchar | 50 | |
| ItemName | nvarchar | -1 | |
| ItemGrId | int | NULL | |
| ItemDesc | nvarchar | -1 | |
| Tax | float | NULL | |
| Unit | nvarchar | 50 | |
| CP | float | NULL | |
| MRP | float | NULL | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 250 | |
| LoginName | nvarchar | 255 | |
| DbID | int | NULL | |

### Table: ItemGr
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| ItemGrID | int | NULL | |
| ItemGrName | nvarchar | -1 | |
| ItemGrPath | nvarchar | -1 | |
| Tax | float | NULL | |
| Dormant | int | NULL | |
| Modtime | float | NULL | |
| cTerminal | nvarchar | 50 | |
| LoginName | nvarchar | 250 | |
| DbID | int | NULL | |

### Table: ItemTr
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| ItemTrId | int | NULL | |
| Acc_ID | int | NULL | |
| InvoiceNo | nvarchar | 50 | |
| InvoiceDate | float | NULL | |
| ItemID | int | NULL | |
| Qty | float | NULL | |
| Rate | float | NULL | |
| Discount | nvarchar | 50 | |
| DisVal | float | NULL | |
| TaxPer | float | NULL | |
| TaxAmt | float | NULL | |
| Total | float | NULL | |
| TrType | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 250 | |
| LoginName | nvarchar | 250 | |
| DbID | int | NULL | |

## Module: Other/Uncategorized
### Table: ----------
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| ----------- | --------- | ------------------------ | |

### Table: AchievementDemarits
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| Id | int | NULL | |
| Title | nvarchar | -1 | |
| Description | nvarchar | 50 | |
| UniReg | int | NULL | |
| AchievementDate | datetime | NULL | |
| AchievementTime | datetime | NULL | |
| Points | int | NULL | |
| RecordType | nvarchar | 255 | |
| Category | nvarchar | 255 | |
| LoginID | int | NULL | |

### Table: ActInRC
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| ActGrRCID | int | NULL | |
| ActGrID | int | NULL | |
| Cls | nvarchar | 255 | |
| AcaSession | nvarchar | 255 | |
| SlRC | int | NULL | |
| LoginName | nvarchar | 255 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| RcHeading | nvarchar | -1 | |
| DbID | int | NULL | |

### Table: ActivityGrades
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| ActivityGradeID | int | NULL | |
| ActivityGrName | nvarchar | 255 | |
| RegNum | bigint | NULL | |
| ActClss | nvarchar | 255 | |
| ActExamName | nvarchar | 255 | |
| StdActMarks | float | NULL | |
| StdActGrades | nvarchar | 2048 | |
| ActSession | nvarchar | 255 | |
| ActGroupID | int | NULL | |
| DesIndicators | nvarchar | 2048 | |
| LoginName | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| UniReg | int | NULL | |
| CDesIndicators | nvarchar | 2048 | |
| CStdActGrades | nvarchar | 2048 | |
| ChangeType | int | NULL | |
| DbID | int | NULL | |

### Table: Appointment
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| AppID | int | NULL | |
| App_Title | nvarchar | -1 | |
| App_Desc | nvarchar | -1 | |
| App_Date | date | NULL | |
| App_Time | datetime | NULL | |
| Priority | nvarchar | 50 | |
| LoginName | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 50 | |
| DbID | int | NULL | |

### Table: Assignment
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| A_ID | int | NULL | |
| A_Title | nvarchar | 50 | |
| A_Subject | nvarchar | 50 | |
| A_Class | nvarchar | 50 | |
| TeachID | int | NULL | |
| A_Image | image | 2147483647 | |
| A_Text | nvarchar | -1 | |
| A_Date | datetime | NULL | |
| Status_P | int | NULL | |
| FileName | nvarchar | -1 | |
| Status_S | int | NULL | |
| HorA | int | NULL | |
| Dormant | int | NULL | |
| LoginName | nvarchar | 50 | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| Selected | int | NULL | |
| DbID | int | NULL | |

### Table: AwareNames
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| AwareNameID | int | NULL | |
| AwareName | nvarchar | 255 | |
| IsReflectedInReportCArd | int | NULL | |
| AwareNameReportCard | nvarchar | 255 | |
| AwareNameMotive | nvarchar | 255 | |
| LoginName | nvarchar | 255 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| AwareNameSn | int | NULL | |
| DbID | int | NULL | |

### Table: Awareness
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| AwareID | int | NULL | |
| RegNumber | bigint | NULL | |
| Clss | nvarchar | 50 | |
| Session | nvarchar | 255 | |
| AwareNameID | int | NULL | |
| AwareName | nvarchar | 255 | |
| AwareValue | nvarchar | 255 | |
| Dormant | int | NULL | |
| cTerminal | nvarchar | 255 | |
| LoginName | nvarchar | 255 | |
| ModTime | float | NULL | |
| UniReg | int | NULL | |
| tOrder | int | NULL | |
| DbID | int | NULL | |

### Table: BellTime
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| RoutinID | int | NULL | |
| Period | int | NULL | |
| PeriodName | nvarchar | 50 | |
| StartTime | nvarchar | 50 | |
| EndTime | nvarchar | 50 | |
| BellOrder | int | NULL | |
| IsBreak | int | NULL | |
| Dormant | int | NULL | |
| LoginName | nvarchar | -1 | |
| ModTime | float | NULL | |
| Terminal | nvarchar | 50 | |
| DbID | int | NULL | |

### Table: CashDenom
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| CDenoID | int | NULL | |
| RecDate | float | NULL | |
| RecNo | int | NULL | |
| UniReg | int | NULL | |
| Denomination | nvarchar | -1 | |
| Received | float | NULL | |
| Returned | float | NULL | |
| LoginName | nvarchar | 255 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| AcaSession | nvarchar | -1 | |
| DbID | int | NULL | |

### Table: Chapter
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| ChapterID | int | NULL | |
| SubID | int | NULL | |
| ChapterName | nvarchar | -1 | |
| Description | nvarchar | -1 | |
| Dormant | int | NULL | |
| LoginName | nvarchar | 50 | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| DbID | int | NULL | |

### Table: CharData
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| CID | int | NULL | |
| SN | int | NULL | |
| AdmissionNo | bigint | NULL | |
| Nationality | nvarchar | 255 | |
| LastExam | nvarchar | 255 | |
| Conduct | nvarchar | 255 | |
| DoApplication | float | NULL | |
| DoIssue | float | NULL | |
| UniReg | int | NULL | |
| TcFile | image | 2147483647 | |
| Remarks | nvarchar | -1 | |
| LoginName | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| AcaSession | nvarchar | 50 | |

### Table: ClassSubRel
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| SubID | int | NULL | |
| Clss | nvarchar | 100 | |
| TeachID | int | NULL | |
| GradeType | nvarchar | 100 | |
| GradeOrMarks | int | NULL | |
| IsElective | int | NULL | |
| AutoGrades | int | NULL | |
| FeatureInReport | int | NULL | |
| SubType | int | NULL | |
| AcaSession | nvarchar | 100 | |
| SubSn | int | NULL | |
| LoginName | nvarchar | 100 | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 100 | |
| Dormant | int | NULL | |
| SubjectExamName | nvarchar | 100 | |
| DbID | int | NULL | |

### Table: Clss
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| ClsId | int | NULL | |
| ClsName | nvarchar | 255 | |
| TeachID | int | NULL | |
| ClassTeacher | nvarchar | 255 | |
| Room | nvarchar | 255 | |
| StdStrength | int | NULL | |
| BoardCode | int | NULL | |
| ClssNum | float | NULL | |
| AcaSession | nvarchar | 255 | |
| Dormant | int | NULL | |
| cTerminal | nvarchar | 255 | |
| LoginName | nvarchar | 255 | |
| ModTime | float | NULL | |
| GSec | int | NULL | |
| DbID | int | NULL | |

### Table: ConvanceMode
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| Mode | nvarchar | 50 | |
| Description | nvarchar | -1 | |
| LoginName | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | -1 | |
| DbID | int | NULL | |

### Table: Counters
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| CounterID | int | NULL | |
| CounterName | nvarchar | -1 | |
| Abbreviation | nvarchar | 50 | |
| Prefix | int | NULL | |
| Terminal | nvarchar | -1 | |
| LoginName | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | -1 | |
| DbID | int | NULL | |

### Table: ExamAttRegister
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| TestID | int | NULL | |
| UniReg | int | NULL | |
| LoginTimeStamp | datetime | NULL | |
| NoOfQuestions | int | NULL | |
| AttemptQuest | int | NULL | |
| CurrectAns | int | NULL | |
| Dormant | int | NULL | |
| LoginName | nvarchar | 50 | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| DbID | int | NULL | |

### Table: FieldOrder
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| FieldName | nvarchar | 255 | |
| FormName | nvarchar | 255 | |
| Description | nvarchar | 255 | |
| TabOrder | int | NULL | |
| ImagePage | float | NULL | |
| IDCardFields | nvarchar | 255 | |
| TableFieldName | nvarchar | -1 | |
| DbID | int | NULL | |
| ReadOnly | int | NULL | |

### Table: Holidays
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| HID | int | NULL | |
| HDate | float | NULL | |
| DateOfEvent | datetime | NULL | |
| Title | nvarchar | 255 | |
| HType | nvarchar | -1 | |
| Month | int | NULL | |
| Year | int | NULL | |
| Clss | nvarchar | 50 | |
| AcaSession | nvarchar | 50 | |
| Descrptn | nvarchar | -1 | |
| Dormant | int | NULL | |
| LoginName | nvarchar | 50 | |
| LoginID | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| IsWhat | nvarchar | 50 | |
| ToUser | int | NULL | |
| MsgType | int | NULL | |
| FileName | nvarchar | -1 | |
| UniReg | int | NULL | |
| FromDate | datetime | NULL | |
| ToDate | datetime | NULL | |
| LeaveStatus | int | NULL | |
| Remarks | nvarchar | -1 | |
| SelectIt | int | NULL | |
| DbID | int | NULL | |

### Table: IDCard
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| ConfName | nvarchar | 50 | |
| tXML | xml | -1 | |
| Dormant | int | NULL | |
| LoginName | nvarchar | 50 | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| SlNo | int | NULL | |
| DbID | int | NULL | |

### Table: Images
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| ImageID | int | NULL | |
| ImageName | nvarchar | 255 | |
| Image | image | 2147483647 | |
| ImageModTime | float | NULL | |
| AccessLevel | int | NULL | |
| Dormant | int | NULL | |
| cTerminal | nvarchar | 255 | |
| LoginName | nvarchar | 255 | |
| ModTime | float | NULL | |
| DbID | int | NULL | |

### Table: Inwards
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| Inwards_ID | int | NULL | |
| Acc_ID | int | NULL | |
| Pay_Head_ID | int | NULL | |
| InvoiceNo | nvarchar | 50 | |
| InvoiceDate | float | NULL | |
| PayMode | nvarchar | 50 | |
| EntryDate | float | NULL | |
| Total | float | NULL | |
| Nurration | nvarchar | 255 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 50 | |
| LoginName | nvarchar | 50 | |
| DbID | int | NULL | |

### Table: Letter
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| TemplateID | int | NULL | |
| TemplateName | nvarchar | 255 | |
| LetterTemplate | ntext | 1073741823 | |
| LoginName | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| SlNo | int | NULL | |
| DbID | int | NULL | |

### Table: Meeting
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| MeetID | int | NULL | |
| UPMID | nvarchar | 50 | |
| Title | nvarchar | -1 | |
| MeetDate | date | NULL | |
| StartTime | datetime | NULL | |
| EndTime | datetime | NULL | |
| Password | nvarchar | 50 | |
| HostVideoON | int | NULL | |
| P_VideoON | int | NULL | |
| Record | int | NULL | |
| Classes | nvarchar | -1 | |
| Dormant | int | NULL | |
| LoginName | nvarchar | 50 | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| Hash | int | NULL | |
| DbID | int | NULL | |

### Table: Notice
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| NoticeID | int | NULL | |
| Title | nvarchar | -1 | |
| Description | nvarchar | -1 | |
| N_Date | float | NULL | |
| AcaSession | nvarchar | 50 | |
| Photo | image | 2147483647 | |
| Priority | nvarchar | 50 | |
| Dormant | int | NULL | |
| LoginName | nvarchar | 50 | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| DbID | int | NULL | |

### Table: Otp
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| MobileNo | nvarchar | 50 | |
| OTP | nvarchar | 50 | |
| DbID | int | NULL | |

### Table: Outwards
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| Outwards_ID | int | NULL | |
| ShipTo | nvarchar | -1 | |
| InvoiceNo | int | NULL | |
| InvoiceDate | float | NULL | |
| Unireg | int | NULL | |
| PayMode | nvarchar | 50 | |
| EntryDate | float | NULL | |
| Total | float | NULL | |
| Nurration | nvarchar | 255 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 50 | |
| LoginName | nvarchar | 50 | |
| Hash | nvarchar | 50 | |
| DbID | int | NULL | |

### Table: Participants
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| MeetID | int | NULL | |
| uniReg | int | NULL | |
| CanJoin | int | NULL | |
| DbID | int | NULL | |

### Table: Questions
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| QuestionID | int | NULL | |
| SubID | int | NULL | |
| ChapterID | int | NULL | |
| QuestText | nvarchar | -1 | |
| QuestImg | image | 2147483647 | |
| Answer | nvarchar | -1 | |
| AnswerImg | image | 2147483647 | |
| DiffLevel | nvarchar | 50 | |
| Option1 | nvarchar | 50 | |
| Option1Img | image | 2147483647 | |
| Option2 | nvarchar | 50 | |
| Option2Img | image | 2147483647 | |
| Option3 | nvarchar | 50 | |
| Option3Img | image | 2147483647 | |
| Selected | int | NULL | |
| Marks | float | NULL | |
| Dormant | int | NULL | |
| LoginName | nvarchar | 50 | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| DbID | int | NULL | |

### Table: ReportCardExceptions
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| ExamName | nvarchar | 50 | |
| AcaSession | nvarchar | 50 | |
| UniReg | int | NULL | |
| LoginName | nvarchar | 50 | |
| ModTime | float | NULL | |
| Dormant | int | NULL | |
| cTerminal | nvarchar | 50 | |

### Table: Routine
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| RoutinID | int | NULL | |
| RoutinName | nvarchar | 50 | |
| Day | int | NULL | |
| Period | int | NULL | |
| ClsName | nvarchar | 50 | |
| SubID | int | NULL | |
| TeachID | int | NULL | |
| Dormant | int | NULL | |
| LoginName | nvarchar | -1 | |
| ModTime | float | NULL | |
| Terminal | nvarchar | 50 | |
| AllocType | int | NULL | |
| SetupID | int | NULL | |
| DbID | int | NULL | |

### Table: RoutineDayPeriods
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| RoutinID | int | NULL | |
| Day | int | NULL | |
| Period | int | NULL | |
| PeriodStatus | int | NULL | |
| Dormant | int | NULL | |
| Terminal | nvarchar | 50 | |
| ModTime | float | NULL | |
| LoginName | nvarchar | -1 | |
| DbID | int | NULL | |

### Table: SMSemails
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| SMSEmailID | int | NULL | |
| FDSDId | int | NULL | |
| RegNum | bigint | NULL | |
| UniReg | int | NULL | |
| Text | nvarchar | -1 | |
| tFile | nvarchar | 255 | |
| Status | int | NULL | |
| dBID | int | NULL | |
| MobNo | nvarchar | -1 | |
| Subject | nvarchar | 255 | |
| email | nvarchar | 255 | |
| SMSorEmail | int | NULL | |
| SendorRecieved | int | NULL | |
| CheckDate | float | NULL | |
| FeeCaption | nvarchar | 255 | |
| SessionName | nvarchar | 50 | |
| TemplateID | nvarchar | 50 | |
| LoginName | nvarchar | 255 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| Name | nvarchar | -1 | |
| Subject8 | nvarchar | -1 | |
| Subject9 | nvarchar | -1 | |
| Subject10 | nvarchar | -1 | |

### Table: SitConfig
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| ConfigID | int | NULL | |
| ConfigName | nvarchar | -1 | |
| RoomNo | nvarchar | 50 | |
| Clss | nvarchar | 50 | |
| Row | int | NULL | |
| Col | int | NULL | |
| sitPerCol | int | NULL | |
| SitArrang | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| LoginName | nvarchar | 50 | |
| cTerminal | nvarchar | 50 | |
| DbID | int | NULL | |

### Table: SitPlan
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| RoomNo | nvarchar | 50 | |
| ConfigID | int | NULL | |
| Clss | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| LoginName | nvarchar | 50 | |
| cTerminal | nvarchar | 50 | |
| DbID | int | NULL | |

### Table: Sitting
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| ConfigID | int | NULL | |
| Row | int | NULL | |
| Col | int | NULL | |
| Unireg | int | NULL | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| LoginName | nvarchar | 50 | |
| cTerminal | nvarchar | 50 | |
| DbID | int | NULL | |

### Table: Template
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| TemplateID | int | NULL | |
| TemplateName | nvarchar | 1024 | |
| TemplateValue | ntext | 1073741823 | |
| TempModTime | float | NULL | |
| Dormant | int | NULL | |
| cTerminal | nvarchar | 255 | |
| LoginName | nvarchar | 255 | |
| ModTime | float | NULL | |
| DbID | int | NULL | |

### Table: TransActivity
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| TransActID | int | NULL | |
| ActivityID | int | NULL | |
| RegNumber | bigint | NULL | |
| TransActValue | float | NULL | |
| TransActDate | float | NULL | |
| TransActObserver | nvarchar | 255 | |
| TeachID | int | NULL | |
| TransActRemarks | nvarchar | 255 | |
| Score | float | NULL | |
| LoginName | nvarchar | 255 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| UniReg | int | NULL | |
| ActGrpID | int | NULL | |
| DbID | int | NULL | |

### Table: smsTemplate
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| smsTempID | int | NULL | |
| TemplateName | nvarchar | 50 | |
| TemplateID | nvarchar | 50 | |
| TemplateSMS | nvarchar | -1 | |
| Dormant | int | NULL | |
| LoginName | nvarchar | 50 | |
| cTerminal | nvarchar | 50 | |
| ModTime | float | NULL | |
| DbID | int | NULL | |

## Module: Student Management
### Table: Attendance
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| AttID | int | NULL | |
| UniReg | int | NULL | |
| RegNum | bigint | NULL | |
| Clss | nvarchar | 50 | |
| Month | int | NULL | |
| Year | int | NULL | |
| AttDate | int | NULL | |
| AcaSession | nvarchar | 50 | |
| Cause | nvarchar | 255 | |
| Remark | nvarchar | 255 | |
| Dormant | int | NULL | |
| LoginName | nvarchar | 50 | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| isAbsent | int | NULL | |
| dBID | int | NULL | |

### Table: AttendanceRegister
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| Clss | nvarchar | 50 | |
| AttDate | date | NULL | |
| DbID | int | NULL | |

### Table: Enquiry
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| enqID | int | NULL | |
| StudentName | nvarchar | -1 | |
| Sex | nvarchar | 50 | |
| FatherName | nvarchar | 50 | |
| MotherName | nvarchar | 50 | |
| forClass | nvarchar | 50 | |
| MobileNo | nvarchar | 250 | |
| email | nvarchar | -1 | |
| EnqDate | date | NULL | |
| ExpectedDate | date | NULL | |
| Remark | nvarchar | -1 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 50 | |
| LoginName | varchar | 50 | |
| DbID | int | NULL | |

### Table: StdDoc
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| DocID | int | NULL | |
| UniReg | int | NULL | |
| DocName | nvarchar | -1 | |
| DocNumber | nvarchar | 50 | |
| DocDate | int | NULL | |
| Photo | image | 2147483647 | |
| SubmittedOn | int | NULL | |
| LoginName | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | -1 | |
| Ext | nvarchar | -1 | |
| DbID | int | NULL | |

### Table: Students
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| StdID | int | NULL | |
| RegNumber | bigint | NULL | |
| FirstName | nvarchar | 255 | |
| MiddleName | nvarchar | 255 | |
| LastName | nvarchar | 255 | |
| Sex | int | NULL | |
| DOB | float | NULL | |
| Religion | nvarchar | 255 | |
| ParentsNamesF | nvarchar | 255 | |
| OccupationF | nvarchar | 255 | |
| QualificationF | nvarchar | 50 | |
| ParentsNamesM | nvarchar | 255 | |
| OccupationM | nvarchar | 255 | |
| QualificationM | nvarchar | 50 | |
| AnnualIncome | float | NULL | |
| PresentClass | nvarchar | 255 | |
| Address | nvarchar | 255 | |
| Address1 | nvarchar | 255 | |
| City | nvarchar | 255 | |
| State | nvarchar | 20 | |
| PostalCode | nvarchar | 20 | |
| PermAddress | nvarchar | 255 | |
| PermAddress1 | nvarchar | 255 | |
| PermCity | nvarchar | 255 | |
| PermState | nvarchar | 20 | |
| PermPostalCode | nvarchar | 20 | |
| StdCategory | nvarchar | 255 | |
| ClassAdmittedTo | nvarchar | 50 | |
| PrevSchool | nvarchar | 255 | |
| StdSession | nvarchar | 255 | |
| StdStatus | int | NULL | |
| Photo | image | 2147483647 | |
| BusRoute | nvarchar | 50 | |
| EmailAddress | nvarchar | 50 | |
| Color_House | nvarchar | 50 | |
| Notes | nvarchar | 255 | |
| PermAilment | nvarchar | 50 | |
| BloodGroup | nvarchar | 50 | |
| Height | nvarchar | 50 | |
| Weight | float | NULL | |
| Teeth | nvarchar | 255 | |
| VisionL | nvarchar | 255 | |
| VisionR | nvarchar | 255 | |
| OralHygiene | nvarchar | 255 | |
| SplAilment | nvarchar | 255 | |
| PermIdentification | nvarchar | 255 | |
| Payable | float | NULL | |
| Dues | float | NULL | |
| PresentRollNo | int | NULL | |
| Testimonials | nvarchar | 255 | |
| HPhone | nvarchar | 50 | |
| MPhone | nvarchar | 50 | |
| DateOfFeeApp | float | NULL | |
| DateOfAdmission | float | NULL | |
| Section | nvarchar | 50 | |
| Nationality | nvarchar | 50 | |
| LGName | nvarchar | 255 | |
| LGAddress1 | nvarchar | 255 | |
| LGAddress2 | nvarchar | 255 | |
| LGPhone | nvarchar | 255 | |
| ConPhone | nvarchar | 255 | |
| BoardNo | nvarchar | 255 | |
| ModTime | float | NULL | |
| Dormant | int | NULL | |
| LoginName | nvarchar | 255 | |
| cTerminal | nvarchar | 255 | |
| UniReg | int | NULL | |
| StdGenCategory | nvarchar | 100 | |
| CounterNo | int | NULL | |
| RegisterNo | nvarchar | -1 | |
| ConveyanceMode | nvarchar | -1 | |
| AdhaarNo | nvarchar | -1 | |
| Hostel | int | NULL | |
| FeePosted | int | NULL | |
| Boarding | nvarchar | -1 | |
| Subjects | nvarchar | -1 | |
| DbID | int | NULL | |
| PEN | nvarchar | 50 | |
| ApaarID | nvarchar | 50 | |
| FatherAAdhar | nvarchar | -1 | |
| MotherAAdhar | nvarchar | -1 | |
| Present | int | NULL | |
| WorkingDays | int | NULL | |
| Verified | int | NULL | |
| MyRegNumber | bigint | NULL | |
| FatherPAN | nvarchar | -1 | |
| MotherPAN | nvarchar | -1 | |

### Table: Students_temp
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| StdID | int | NULL | |
| RegNumber | bigint | NULL | |
| FirstName | nvarchar | 255 | |
| MiddleName | nvarchar | 255 | |
| LastName | nvarchar | 255 | |
| Sex | int | NULL | |
| DOB | float | NULL | |
| Religion | nvarchar | 255 | |
| ParentsNamesF | nvarchar | 255 | |
| DesignationF | nvarchar | 50 | |
| OccupationF | nvarchar | 255 | |
| QualificationF | nvarchar | 50 | |
| ParentsNamesM | nvarchar | 255 | |
| DesignationM | nvarchar | 50 | |
| OccupationM | nvarchar | 255 | |
| QualificationM | nvarchar | 50 | |
| AnnualIncome | float | NULL | |
| PresentClass | nvarchar | 255 | |
| Address | nvarchar | 255 | |
| Address1 | nvarchar | 255 | |
| City | nvarchar | 255 | |
| State | nvarchar | 20 | |
| PostalCode | nvarchar | 20 | |
| PermAddress | nvarchar | 255 | |
| PermAddress1 | nvarchar | 255 | |
| PermCity | nvarchar | 255 | |
| PermState | nvarchar | 20 | |
| PermPostalCode | nvarchar | 20 | |
| StdCategory | nvarchar | 255 | |
| ClassAdmittedTo | nvarchar | 50 | |
| PrevSchool | nvarchar | 255 | |
| StdSession | nvarchar | 255 | |
| StdStatus | int | NULL | |
| Photo | image | 2147483647 | |
| BusRoute | nvarchar | 50 | |
| EmailAddress | nvarchar | 50 | |
| Color_House | nvarchar | 50 | |
| Notes | nvarchar | 255 | |
| PermAilment | nvarchar | 50 | |
| BloodGroup | nvarchar | 50 | |
| Height | nvarchar | 50 | |
| Weight | float | NULL | |
| Teeth | nvarchar | 255 | |
| VisionL | nvarchar | 255 | |
| VisionR | nvarchar | 255 | |
| OralHygiene | nvarchar | 255 | |
| SplAilment | nvarchar | 255 | |
| PermIdentification | nvarchar | 255 | |
| Payable | float | NULL | |
| Dues | float | NULL | |
| PresentRollNo | int | NULL | |
| Testimonials | nvarchar | 255 | |
| HPhone | nvarchar | 50 | |
| MPhone | nvarchar | 50 | |
| DateOfFeeApp | float | NULL | |
| DateOfAdmission | float | NULL | |
| Section | nvarchar | 50 | |
| Nationality | nvarchar | 50 | |
| LGName | nvarchar | 255 | |
| LGAddress1 | nvarchar | 255 | |
| LGAddress2 | nvarchar | 255 | |
| LGPhone | nvarchar | 255 | |
| ConPhone | nvarchar | 255 | |
| BoardNo | nvarchar | 255 | |
| ModTime | float | NULL | |
| Dormant | int | NULL | |
| LoginName | nvarchar | 255 | |
| cTerminal | nvarchar | 255 | |
| UniReg | int | NULL | |
| StdGenCategory | nvarchar | 100 | |
| CounterNo | int | NULL | |
| RegisterNo | nvarchar | -1 | |
| ConveyanceMode | nvarchar | -1 | |
| AdhaarNo | nvarchar | -1 | |
| Hostel | int | NULL | |
| FeePosted | int | NULL | |
| Boarding | nvarchar | -1 | |
| Subjects | nvarchar | -1 | |
| Handicapped | int | NULL | |
| OnlyChild | int | NULL | |
| MinorityComm | int | NULL | |
| Board | nvarchar | -1 | |
| Eng | float | NULL | |
| HindiSanUrdu | float | NULL | |
| Math | float | NULL | |
| Science | float | NULL | |
| SST | float | NULL | |
| GTotal | float | NULL | |
| Percentage | float | NULL | |
| PerMarksMathHindiEVS | float | NULL | |
| PerMarksEngSst | float | NULL | |
| Stram | nvarchar | -1 | |
| Sub1 | nvarchar | 50 | |
| Sub2 | nvarchar | 50 | |
| Sub3 | nvarchar | 50 | |
| Sub4 | nvarchar | 50 | |
| Sub5 | nvarchar | 50 | |
| Sub6 | nvarchar | 50 | |
| MemNCC | int | NULL | |
| NCCMarksGrade | nvarchar | 50 | |
| AnySports | nvarchar | 50 | |
| Representation | int | NULL | |
| ReprDtls | nvarchar | -1 | |
| hash | nvarchar | -1 | |
| DateofBirth | datetime | NULL | |
| DateofAdd | datetime | NULL | |
| schoolNo | nvarchar | 50 | |
| centerNo | nvarchar | 50 | |
| UserName | nvarchar | 50 | |
| Password | nvarchar | 50 | |
| Paid | int | NULL | |
| TxNo | nvarchar | 50 | |
| inMeritList | int | NULL | |
| DOBCertificate | nvarchar | -1 | |
| MarkSheet | nvarchar | -1 | |
| TC | nvarchar | -1 | |
| CharacterCert | nvarchar | -1 | |
| MigCert | nvarchar | -1 | |
| FamilyPhoto | nvarchar | -1 | |
| DbID | int | NULL | |
| DateOfTest | nvarchar | 50 | |
| TimeOfTest | nvarchar | 50 | |
| VenuOfTest | nvarchar | -1 | |
| ResidanceType | nvarchar | -1 | |
| Merit | int | NULL | |
| AdmissionDate | float | NULL | |
| FatherAadharNo | nvarchar | -1 | |
| MotherAadharNo | nvarchar | -1 | |
| PEN | nvarchar | -1 | |
| ApaarID | nvarchar | -1 | |
| MarksDetails | nvarchar | -1 | |

### Table: TcData
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| TcID | int | NULL | |
| SN | int | NULL | |
| AdmissionNo | bigint | NULL | |
| Nationality | nvarchar | 255 | |
| ScST | nvarchar | -1 | |
| LastExam | nvarchar | 255 | |
| Foiled | nvarchar | 255 | |
| Subject1 | nvarchar | 255 | |
| Subject2 | nvarchar | 255 | |
| Subject3 | nvarchar | 255 | |
| Subject4 | nvarchar | 255 | |
| Subject5 | nvarchar | 255 | |
| Subject6 | nvarchar | 255 | |
| Subject7 | nvarchar | 255 | |
| Qualified | nvarchar | 255 | |
| PromotedClass | nvarchar | -1 | |
| DuesPaid | nvarchar | 255 | |
| Concession | nvarchar | 255 | |
| Workingday | int | NULL | |
| Present | int | NULL | |
| NccGg | nvarchar | 255 | |
| CurricularActivities | nvarchar | 255 | |
| Conduct | nvarchar | 255 | |
| DoApplication | float | NULL | |
| DoIssue | float | NULL | |
| ReasonOfTC | nvarchar | -1 | |
| Remarks | nvarchar | -1 | |
| LoginName | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | 255 | |
| UniReg | int | NULL | |
| TcFile | image | 2147483647 | |
| RollCode | nvarchar | -1 | |
| RollNo | nvarchar | -1 | |
| PassingYear | nvarchar | -1 | |
| CompSub | nvarchar | -1 | |
| Division | nvarchar | -1 | |
| Character | nvarchar | -1 | |
| Promotion | nvarchar | -1 | |
| Subject8 | nvarchar | -1 | |
| Subject9 | nvarchar | -1 | |
| Subject10 | nvarchar | -1 | |
| BookNo | int | NULL | |
| DbID | int | NULL | |
| AcaSession | nvarchar | 50 | |

## Module: Transport
### Table: Conveyance
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| ConID | int | NULL | |
| Unireg | int | NULL | |
| RouteID | int | NULL | |
| StopID | int | NULL | |
| DateFrom | float | NULL | |
| LoginName | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | -1 | |
| DbID | int | NULL | |

### Table: Driver
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| DriverID | int | NULL | |
| Driver | nvarchar | -1 | |
| Photo | image | 2147483647 | |
| LicenceNo | nvarchar | -1 | |
| DriverAddress | nvarchar | -1 | |
| ContactNo | nvarchar | -1 | |
| Status | int | NULL | |
| LoginName | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | -1 | |
| DbID | int | NULL | |

### Table: DriverOnVehicle
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| DriverID | int | NULL | |
| VehicleID | int | NULL | |
| DateFrom | float | NULL | |
| LoginName | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | -1 | |
| DbID | int | NULL | |

### Table: Route
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| RouteID | int | NULL | |
| RouteName | nvarchar | -1 | |
| VehicleID | int | NULL | |
| Mode | nvarchar | 50 | |
| StopID | int | NULL | |
| StopTimeFrom | nvarchar | 50 | |
| StopTimeTo | nvarchar | 50 | |
| StopOrder | int | NULL | |
| R_Desc | nvarchar | -1 | |
| LoginName | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | -1 | |
| DbID | int | NULL | |

### Table: Stops
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| StopID | int | NULL | |
| StopName | nvarchar | -1 | |
| StopDesc | nvarchar | -1 | |
| Mode | nvarchar | 50 | |
| Fare | float | NULL | |
| AppFrom | int | NULL | |
| LoginName | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | -1 | |
| DbID | int | NULL | |
| AcaSession | nvarchar | 50 | |

### Table: Vehicle
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| VehicleID | int | NULL | |
| Name | nvarchar | -1 | |
| RegNumber | nvarchar | -1 | |
| VehicleDtls | nvarchar | -1 | |
| Capacity | int | NULL | |
| Driver | nvarchar | -1 | |
| Photo | image | 2147483647 | |
| LicenceNo | nvarchar | -1 | |
| DriverAddress | nvarchar | -1 | |
| ContactNo | nvarchar | -1 | |
| Mode | nvarchar | -1 | |
| LoginName | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | -1 | |
| DbID | int | NULL | |
| Mileage | float | NULL | |

### Table: VehicleonRt
| Column Name | Data Type | Max Length | Notes |
|---|---|---|---|
| AutoID | int | NULL | |
| VonRtID | int | NULL | |
| RouteID | int | NULL | |
| VehicleID | int | NULL | |
| FromDate | int | NULL | |
| LoginName | nvarchar | 50 | |
| Dormant | int | NULL | |
| ModTime | float | NULL | |
| cTerminal | nvarchar | -1 | |
| DbID | int | NULL | |

