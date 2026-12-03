# reda: Reference Data

93 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Not enforced* are the rules of the specification that cannot be checked on the message, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Not enforced |
|:-:|---|---|--:|--:|--:|
| ✅ | `reda.001.001.02` | Price Report | 253 | 23 | 12 |
| ✅ | `reda.001.001.03` | Price Report | 322 | 18 | 8 |
| ✅ | `reda.001.001.04` | Price Report | 326 | 19 | 9 |
| ✅ | `reda.001.001.05` **latest** | Price Report | 373 | 20 | 16 |
| ✅ | `reda.002.001.02` | Price Report Cancellation | 232 | 23 | 12 |
| ✅ | `reda.002.001.03` | Price Report Cancellation | 301 | 18 | 8 |
| ✅ | `reda.002.001.04` | Price Report Cancellation | 313 | 20 | 8 |
| ✅ | `reda.002.001.05` **latest** | Price Report Cancellation | 358 | 21 | 15 |
| ✅ | `reda.003.001.02` | Price Report Correction | 415 | 46 | 24 |
| ✅ | `reda.003.001.03` **latest** | Price Report Correction | 542 | 36 | 16 |
| ✅ | `reda.004.001.02` | Fund Processing Passport Report | 364 | 12 | 17 |
| ✅ | `reda.004.001.03` | Fund Reference Data Report | 1,004 | 35 | 38 |
| ✅ | `reda.004.001.04` | Fund Reference Data Report | 1,004 | 35 | 38 |
| ✅ | `reda.004.001.05` | Fund Reference Data Report | 1,043 | 37 | 40 |
| ✅ | `reda.004.001.06` | Fund Reference Data Report | 1,049 | 37 | 40 |
| ✅ | `reda.004.001.07` **latest** | Fund Reference Data Report | 1,057 | 41 | 40 |
| ✅ | `reda.005.001.02` | Investment Fund Report Request | 91 | 0 | 1 |
| ✅ | `reda.005.001.03` **latest** | Investment Fund Report Request | 102 | 4 | 2 |
| ✅ | `reda.006.001.01` **latest** | Security Creation Request | 1,211 | 18 | 53 |
| ✅ | `reda.007.001.01` **latest** | Security Maintenance Request | 4,877 | 76 | 214 |
| ✅ | `reda.008.001.01` **latest** | Security Creation Status Advice | 71 | 7 | 4 |
| ✅ | `reda.009.001.01` **latest** | Security Activity Advice | 37 | 4 | 2 |
| ✅ | `reda.010.001.01` **latest** | Security Query | 435 | 4 | 4 |
| ✅ | `reda.012.001.01` **latest** | Security Report | 1,495 | 26 | 57 |
| ✅ | `reda.013.001.01` **latest** | Security Deletion Request | 21 | 4 | 2 |
| ✅ | `reda.014.001.01` | Party Creation Request | 124 | 0 | 3 |
| ✅ | `reda.014.001.02` **latest** | Party Creation Request | 127 | 0 | 3 |
| ✅ | `reda.015.001.01` **latest** | Party Query | 138 | 0 | 4 |
| ✅ | `reda.016.001.01` **latest** | Party Status Advice | 64 | 1 | 4 |
| ✅ | `reda.017.001.01` | Party Report | 195 | 0 | 7 |
| ✅ | `reda.017.001.02` **latest** | Party Report | 202 | 0 | 7 |
| ✅ | `reda.018.001.01` **latest** | Securities Account Creation Request | 81 | 0 | 2 |
| ✅ | `reda.019.001.01` **latest** | Securities Account Query | 131 | 0 | 4 |
| ✅ | `reda.020.001.01` **latest** | Securities Account Status Advice | 28 | 2 | 3 |
| ✅ | `reda.021.001.01` **latest** | Securities Account Report | 121 | 0 | 6 |
| ✅ | `reda.022.001.01` | Party Modification Request | 142 | 0 | 5 |
| ✅ | `reda.022.001.02` **latest** | Party Modification Request | 154 | 0 | 5 |
| ✅ | `reda.023.001.01` **latest** | Securities Account Modification Request | 33 | 0 | 2 |
| ✅ | `reda.024.001.01` **latest** | Collateral Value Creation Request | 135 | 4 | 2 |
| ✅ | `reda.025.001.01` **latest** | Eligible Securities Creation Request | 96 | 4 | 2 |
| ✅ | `reda.026.001.01` **latest** | Eligible Counterpart CSD Creation Request | 224 | 0 | 2 |
| ✅ | `reda.027.001.01` **latest** | Close Link Creation Request | 159 | 4 | 2 |
| ✅ | `reda.028.001.01` **latest** | Collateral Data Status Advice | 49 | 8 | 6 |
| ✅ | `reda.029.001.01` **latest** | Security Maintenance Status Advice | 71 | 7 | 4 |
| ✅ | `reda.030.001.01` **latest** | Security Deletion Status Advice | 71 | 7 | 4 |
| ✅ | `reda.031.001.01` **latest** | Party Deletion Request | 52 | 0 | 1 |
| ✅ | `reda.032.001.01` **latest** | Securities Account Deletion Request | 15 | 0 | 1 |
| ✅ | `reda.033.001.01` **latest** | Securities Audit Trail Query | 34 | 4 | 2 |
| ✅ | `reda.034.001.01` **latest** | Securities Audit Trail Report | 65 | 4 | 4 |
| ✅ | `reda.035.001.01` **latest** | Securities Account Activity Advice | 31 | 0 | 1 |
| ✅ | `reda.036.001.01` **latest** | Securities Account Audit Trail Query | 28 | 0 | 1 |
| ✅ | `reda.037.001.01` **latest** | Securities Account Audit Trail Report | 59 | 0 | 3 |
| ✅ | `reda.041.001.01` | Party Activity Advice | 237 | 0 | 7 |
| ✅ | `reda.041.001.02` **latest** | Party Activity Advice | 255 | 0 | 7 |
| ✅ | `reda.042.001.01` **latest** | Party Audit Trail Query | 65 | 0 | 1 |
| ✅ | `reda.043.001.01` | Party Audit Trail Report | 267 | 0 | 9 |
| ✅ | `reda.043.001.02` **latest** | Party Audit Trail Report | 290 | 0 | 9 |
| ✅ | `reda.044.001.01` **latest** | Eligible Counterpart CSD Status Advice | 19 | 1 | 3 |
| ✅ | `reda.045.001.01` **latest** | Security CSD Link Creation Request | 265 | 7 | 2 |
| ✅ | `reda.046.001.01` **latest** | Security CSD Link Maintenance Request | 176 | 4 | 2 |
| ✅ | `reda.047.001.01` **latest** | Security CSD Link Status Advice | 180 | 5 | 4 |
| ✅ | `reda.049.001.01` **latest** | Account Link Creation Request | 67 | 3 | 4 |
| ✅ | `reda.050.001.01` **latest** | Account Link Maintenance Request | 63 | 3 | 4 |
| ✅ | `reda.051.001.01` **latest** | Account Link Status Advice | 68 | 4 | 6 |
| ✅ | `reda.056.001.01` **latest** | Standing Settlement Instruction | 322 | 9 | 3 |
| ✅ | `reda.057.001.01` **latest** | Standing Settlement Instruction Deletion | 54 | 0 | 3 |
| ✅ | `reda.058.001.01` **latest** | Standing Settlement Instruction Status Advice | 119 | 0 | 12 |
| ✅ | `reda.059.001.01` **latest** | Standing Settlement Instruction Cancellation | 56 | 0 | 3 |
| ✅ | `reda.060.001.01` | Netting Cut Off Reference Data Update Request | 114 | 0 | 4 |
| ✅ | `reda.060.001.02` **latest** | Netting Cut Off Reference Data Update Request | 114 | 0 | 4 |
| ✅ | `reda.061.001.01` | Netting Cut Off Reference Data Report | 150 | 0 | 5 |
| ✅ | `reda.061.001.02` **latest** | Netting Cut Off Reference Data Report | 150 | 0 | 5 |
| ✅ | `reda.064.001.02` **latest** | Calendar Query | 26 | 0 | 4 |
| ✅ | `reda.065.001.02` **latest** | Calendar Report | 53 | 0 | 7 |
| ✅ | `reda.066.001.01` | Request To Pay Creditor Enrolment Request | 469 | 0 | 23 |
| ✅ | `reda.066.001.02` **latest** | Request To Pay Creditor Enrolment Request | 499 | 0 | 23 |
| ✅ | `reda.067.001.01` | Request To Pay Creditor Enrolment Amendment Request | 733 | 0 | 37 |
| ✅ | `reda.067.001.02` **latest** | Request To Pay Creditor Enrolment Amendment Request | 781 | 0 | 37 |
| ✅ | `reda.068.001.01` | Request To Pay Creditor Enrolment Cancellation Request | 473 | 0 | 24 |
| ✅ | `reda.068.001.02` **latest** | Request To Pay Creditor Enrolment Cancellation Request | 506 | 0 | 24 |
| ✅ | `reda.069.001.01` | Request To Pay Creditor Enrolment Status Report | 483 | 1 | 25 |
| ✅ | `reda.069.001.02` **latest** | Request To Pay Creditor Enrolment Status Report | 516 | 1 | 25 |
| ✅ | `reda.070.001.01` | Request To Pay Debtor Activation Request | 653 | 0 | 33 |
| ✅ | `reda.070.001.02` **latest** | Request To Pay Debtor Activation Request | 700 | 0 | 33 |
| ✅ | `reda.071.001.01` | Request To Pay Debtor Activation Amendment Request | 1,203 | 0 | 63 |
| ✅ | `reda.071.001.02` **latest** | Request To Pay Debtor Activation Amendment Request | 1,290 | 0 | 63 |
| ✅ | `reda.072.001.01` | Request To Pay Debtor Activation Cancellation Request | 758 | 0 | 40 |
| ✅ | `reda.072.001.02` **latest** | Request To Pay Debtor Activation Cancellation Request | 813 | 0 | 40 |
| ✅ | `reda.073.001.01` | Request To Pay Debtor Activation Status Report | 768 | 1 | 41 |
| ✅ | `reda.073.001.02` **latest** | Request To Pay Debtor Activation Status Report | 823 | 1 | 41 |
| ✅ | `reda.074.001.01` **latest** | Triparty Collateral Unilateral Removal Request | 238 | 9 | 8 |
| ✅ | `reda.075.001.01` **latest** | Eligible Securities Deletion Request | 96 | 4 | 2 |
| ✅ | `reda.077.001.01` **latest** | Close Link Deletion Request | 159 | 4 | 2 |

[All areas](../MessageCoverage.md)
