# reda: Reference Data

93 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `reda.001.001.02` | Price Report | 253 | 23 | 2 | 11 |
| ✅ | `reda.001.001.03` | Price Report | 322 | 18 | 3 | 6 |
| ✅ | `reda.001.001.04` | Price Report | 326 | 19 | 3 | 7 |
| ✅ | `reda.001.001.05` **latest** | Price Report | 373 | 20 | 3 | 14 |
| ✅ | `reda.002.001.02` | Price Report Cancellation | 232 | 23 | 2 | 11 |
| ✅ | `reda.002.001.03` | Price Report Cancellation | 301 | 18 | 3 | 6 |
| ✅ | `reda.002.001.04` | Price Report Cancellation | 313 | 20 | 3 | 6 |
| ✅ | `reda.002.001.05` **latest** | Price Report Cancellation | 358 | 21 | 3 | 13 |
| ✅ | `reda.003.001.02` | Price Report Correction | 415 | 46 | 4 | 22 |
| ✅ | `reda.003.001.03` **latest** | Price Report Correction | 542 | 36 | 6 | 12 |
| ✅ | `reda.004.001.02` | Fund Processing Passport Report | 364 | 12 | 3 | 15 |
| ✅ | `reda.004.001.03` | Fund Reference Data Report | 1,004 | 35 | 12 | 37 |
| ✅ | `reda.004.001.04` | Fund Reference Data Report | 1,004 | 35 | 12 | 37 |
| ✅ | `reda.004.001.05` | Fund Reference Data Report | 1,043 | 37 | 8 | 39 |
| ✅ | `reda.004.001.06` | Fund Reference Data Report | 1,049 | 37 | 8 | 39 |
| ✅ | `reda.004.001.07` **latest** | Fund Reference Data Report | 1,057 | 41 | 8 | 39 |
| ✅ | `reda.005.001.02` | Investment Fund Report Request | 91 | 0 | 1 | 1 |
| ✅ | `reda.005.001.03` **latest** | Investment Fund Report Request | 102 | 4 | 1 | 2 |
| ✅ | `reda.006.001.01` **latest** | Security Creation Request | 1,211 | 18 | 3 | 52 |
| ✅ | `reda.007.001.01` **latest** | Security Maintenance Request | 4,877 | 76 | 14 | 209 |
| ✅ | `reda.008.001.01` **latest** | Security Creation Status Advice | 71 | 7 | 2 | 3 |
| ✅ | `reda.009.001.01` **latest** | Security Activity Advice | 37 | 4 | 2 | 1 |
| ✅ | `reda.010.001.01` **latest** | Security Query | 435 | 4 | 3 | 2 |
| ✅ | `reda.012.001.01` **latest** | Security Report | 1,495 | 26 | 5 | 56 |
| ✅ | `reda.013.001.01` **latest** | Security Deletion Request | 21 | 4 | 2 | 1 |
| ✅ | `reda.014.001.01` | Party Creation Request | 124 | 0 | 1 | 2 |
| ✅ | `reda.014.001.02` **latest** | Party Creation Request | 127 | 0 | 1 | 2 |
| ✅ | `reda.015.001.01` **latest** | Party Query | 138 | 0 | 1 | 3 |
| ✅ | `reda.016.001.01` **latest** | Party Status Advice | 64 | 1 | 2 | 2 |
| ✅ | `reda.017.001.01` | Party Report | 195 | 0 | 1 | 6 |
| ✅ | `reda.017.001.02` **latest** | Party Report | 202 | 0 | 1 | 6 |
| ✅ | `reda.018.001.01` **latest** | Securities Account Creation Request | 81 | 0 | 1 | 1 |
| ✅ | `reda.019.001.01` **latest** | Securities Account Query | 131 | 0 | 1 | 3 |
| ✅ | `reda.020.001.01` **latest** | Securities Account Status Advice | 28 | 2 | 1 | 2 |
| ✅ | `reda.021.001.01` **latest** | Securities Account Report | 121 | 0 | 1 | 5 |
| ✅ | `reda.022.001.01` | Party Modification Request | 142 | 0 | 1 | 4 |
| ✅ | `reda.022.001.02` **latest** | Party Modification Request | 154 | 0 | 1 | 4 |
| ✅ | `reda.023.001.01` **latest** | Securities Account Modification Request | 33 | 0 | 1 | 1 |
| ✅ | `reda.024.001.01` **latest** | Collateral Value Creation Request | 135 | 4 | 2 | 1 |
| ✅ | `reda.025.001.01` **latest** | Eligible Securities Creation Request | 96 | 4 | 2 | 1 |
| ✅ | `reda.026.001.01` **latest** | Eligible Counterpart CSD Creation Request | 224 | 0 | 1 | 1 |
| ✅ | `reda.027.001.01` **latest** | Close Link Creation Request | 159 | 4 | 2 | 1 |
| ✅ | `reda.028.001.01` **latest** | Collateral Data Status Advice | 49 | 8 | 2 | 5 |
| ✅ | `reda.029.001.01` **latest** | Security Maintenance Status Advice | 71 | 7 | 2 | 3 |
| ✅ | `reda.030.001.01` **latest** | Security Deletion Status Advice | 71 | 7 | 2 | 3 |
| ✅ | `reda.031.001.01` **latest** | Party Deletion Request | 52 | 0 | 1 | 0 |
| ✅ | `reda.032.001.01` **latest** | Securities Account Deletion Request | 15 | 0 | 1 | 0 |
| ✅ | `reda.033.001.01` **latest** | Securities Audit Trail Query | 34 | 4 | 2 | 1 |
| ✅ | `reda.034.001.01` **latest** | Securities Audit Trail Report | 65 | 4 | 2 | 3 |
| ✅ | `reda.035.001.01` **latest** | Securities Account Activity Advice | 31 | 0 | 1 | 0 |
| ✅ | `reda.036.001.01` **latest** | Securities Account Audit Trail Query | 28 | 0 | 1 | 0 |
| ✅ | `reda.037.001.01` **latest** | Securities Account Audit Trail Report | 59 | 0 | 1 | 2 |
| ✅ | `reda.041.001.01` | Party Activity Advice | 237 | 0 | 1 | 6 |
| ✅ | `reda.041.001.02` **latest** | Party Activity Advice | 255 | 0 | 1 | 6 |
| ✅ | `reda.042.001.01` **latest** | Party Audit Trail Query | 65 | 0 | 1 | 0 |
| ✅ | `reda.043.001.01` | Party Audit Trail Report | 267 | 0 | 1 | 8 |
| ✅ | `reda.043.001.02` **latest** | Party Audit Trail Report | 290 | 0 | 1 | 8 |
| ✅ | `reda.044.001.01` **latest** | Eligible Counterpart CSD Status Advice | 19 | 1 | 1 | 2 |
| ✅ | `reda.045.001.01` **latest** | Security CSD Link Creation Request | 265 | 7 | 2 | 1 |
| ✅ | `reda.046.001.01` **latest** | Security CSD Link Maintenance Request | 176 | 4 | 2 | 1 |
| ✅ | `reda.047.001.01` **latest** | Security CSD Link Status Advice | 180 | 5 | 2 | 3 |
| ✅ | `reda.049.001.01` **latest** | Account Link Creation Request | 67 | 3 | 1 | 3 |
| ✅ | `reda.050.001.01` **latest** | Account Link Maintenance Request | 63 | 3 | 1 | 3 |
| ✅ | `reda.051.001.01` **latest** | Account Link Status Advice | 68 | 4 | 1 | 5 |
| ✅ | `reda.056.001.01` **latest** | Standing Settlement Instruction | 322 | 9 | 1 | 2 |
| ✅ | `reda.057.001.01` **latest** | Standing Settlement Instruction Deletion | 54 | 0 | 1 | 2 |
| ✅ | `reda.058.001.01` **latest** | Standing Settlement Instruction Status Advice | 119 | 0 | 1 | 11 |
| ✅ | `reda.059.001.01` **latest** | Standing Settlement Instruction Cancellation | 56 | 0 | 1 | 2 |
| ✅ | `reda.060.001.01` | Netting Cut Off Reference Data Update Request | 114 | 0 | 1 | 3 |
| ✅ | `reda.060.001.02` **latest** | Netting Cut Off Reference Data Update Request | 114 | 0 | 1 | 3 |
| ✅ | `reda.061.001.01` | Netting Cut Off Reference Data Report | 150 | 0 | 1 | 4 |
| ✅ | `reda.061.001.02` **latest** | Netting Cut Off Reference Data Report | 150 | 0 | 1 | 4 |
| ✅ | `reda.064.001.02` **latest** | Calendar Query | 26 | 0 | 1 | 3 |
| ✅ | `reda.065.001.02` **latest** | Calendar Report | 53 | 0 | 1 | 6 |
| ✅ | `reda.066.001.01` | Request To Pay Creditor Enrolment Request | 469 | 0 | 1 | 22 |
| ✅ | `reda.066.001.02` **latest** | Request To Pay Creditor Enrolment Request | 499 | 0 | 1 | 22 |
| ✅ | `reda.067.001.01` | Request To Pay Creditor Enrolment Amendment Request | 734 | 1 | 2 | 34 |
| ✅ | `reda.067.001.02` **latest** | Request To Pay Creditor Enrolment Amendment Request | 782 | 1 | 2 | 34 |
| ✅ | `reda.068.001.01` | Request To Pay Creditor Enrolment Cancellation Request | 474 | 1 | 2 | 21 |
| ✅ | `reda.068.001.02` **latest** | Request To Pay Creditor Enrolment Cancellation Request | 507 | 1 | 2 | 21 |
| ✅ | `reda.069.001.01` | Request To Pay Creditor Enrolment Status Report | 484 | 2 | 2 | 22 |
| ✅ | `reda.069.001.02` **latest** | Request To Pay Creditor Enrolment Status Report | 517 | 2 | 2 | 22 |
| ✅ | `reda.070.001.01` | Request To Pay Debtor Activation Request | 653 | 0 | 1 | 32 |
| ✅ | `reda.070.001.02` **latest** | Request To Pay Debtor Activation Request | 700 | 0 | 1 | 32 |
| ✅ | `reda.071.001.01` | Request To Pay Debtor Activation Amendment Request | 1,204 | 1 | 2 | 60 |
| ✅ | `reda.071.001.02` **latest** | Request To Pay Debtor Activation Amendment Request | 1,291 | 1 | 2 | 60 |
| ✅ | `reda.072.001.01` | Request To Pay Debtor Activation Cancellation Request | 759 | 1 | 2 | 37 |
| ✅ | `reda.072.001.02` **latest** | Request To Pay Debtor Activation Cancellation Request | 814 | 1 | 2 | 37 |
| ✅ | `reda.073.001.01` | Request To Pay Debtor Activation Status Report | 769 | 2 | 2 | 38 |
| ✅ | `reda.073.001.02` **latest** | Request To Pay Debtor Activation Status Report | 824 | 2 | 2 | 38 |
| ✅ | `reda.074.001.01` **latest** | Triparty Collateral Unilateral Removal Request | 238 | 9 | 1 | 7 |
| ✅ | `reda.075.001.01` **latest** | Eligible Securities Deletion Request | 96 | 4 | 2 | 1 |
| ✅ | `reda.077.001.01` **latest** | Close Link Deletion Request | 159 | 4 | 2 | 1 |

[All areas](../MessageCoverage.md)
