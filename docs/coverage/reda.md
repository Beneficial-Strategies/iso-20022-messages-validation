# reda: Reference Data

93 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `reda.001.001.02` | Price Report | 264 | 23 | 2 | 0 |
| ✅ | `reda.001.001.03` | Price Report | 328 | 18 | 3 | 0 |
| ✅ | `reda.001.001.04` | Price Report | 333 | 19 | 3 | 0 |
| ✅ | `reda.001.001.05` **latest** | Price Report | 387 | 20 | 3 | 0 |
| ✅ | `reda.002.001.02` | Price Report Cancellation | 243 | 23 | 2 | 0 |
| ✅ | `reda.002.001.03` | Price Report Cancellation | 307 | 18 | 3 | 0 |
| ✅ | `reda.002.001.04` | Price Report Cancellation | 319 | 20 | 3 | 0 |
| ✅ | `reda.002.001.05` **latest** | Price Report Cancellation | 371 | 21 | 3 | 0 |
| ✅ | `reda.003.001.02` | Price Report Correction | 437 | 46 | 4 | 0 |
| ✅ | `reda.003.001.03` **latest** | Price Report Correction | 554 | 36 | 6 | 0 |
| ✅ | `reda.004.001.02` | Fund Processing Passport Report | 379 | 12 | 3 | 0 |
| ✅ | `reda.004.001.03` | Fund Reference Data Report | 1,041 | 35 | 12 | 0 |
| ✅ | `reda.004.001.04` | Fund Reference Data Report | 1,041 | 35 | 12 | 0 |
| ✅ | `reda.004.001.05` | Fund Reference Data Report | 1,082 | 37 | 8 | 0 |
| ✅ | `reda.004.001.06` | Fund Reference Data Report | 1,088 | 37 | 8 | 0 |
| ✅ | `reda.004.001.07` **latest** | Fund Reference Data Report | 1,096 | 41 | 8 | 0 |
| ✅ | `reda.005.001.02` | Investment Fund Report Request | 92 | 0 | 1 | 0 |
| ✅ | `reda.005.001.03` **latest** | Investment Fund Report Request | 104 | 4 | 1 | 0 |
| ✅ | `reda.006.001.01` **latest** | Security Creation Request | 1,263 | 18 | 3 | 0 |
| ✅ | `reda.007.001.01` **latest** | Security Maintenance Request | 5,086 | 76 | 14 | 0 |
| ✅ | `reda.008.001.01` **latest** | Security Creation Status Advice | 74 | 7 | 2 | 0 |
| ✅ | `reda.009.001.01` **latest** | Security Activity Advice | 38 | 4 | 2 | 0 |
| ✅ | `reda.010.001.01` **latest** | Security Query | 437 | 4 | 3 | 0 |
| ✅ | `reda.012.001.01` **latest** | Security Report | 1,551 | 26 | 5 | 0 |
| ✅ | `reda.013.001.01` **latest** | Security Deletion Request | 22 | 4 | 2 | 0 |
| ✅ | `reda.014.001.01` | Party Creation Request | 126 | 0 | 1 | 0 |
| ✅ | `reda.014.001.02` **latest** | Party Creation Request | 129 | 0 | 1 | 0 |
| ✅ | `reda.015.001.01` **latest** | Party Query | 141 | 0 | 1 | 0 |
| ✅ | `reda.016.001.01` **latest** | Party Status Advice | 66 | 1 | 2 | 0 |
| ✅ | `reda.017.001.01` | Party Report | 201 | 0 | 1 | 0 |
| ✅ | `reda.017.001.02` **latest** | Party Report | 208 | 0 | 1 | 0 |
| ✅ | `reda.018.001.01` **latest** | Securities Account Creation Request | 82 | 0 | 1 | 0 |
| ✅ | `reda.019.001.01` **latest** | Securities Account Query | 134 | 0 | 1 | 0 |
| ✅ | `reda.020.001.01` **latest** | Securities Account Status Advice | 30 | 2 | 1 | 0 |
| ✅ | `reda.021.001.01` **latest** | Securities Account Report | 126 | 0 | 1 | 0 |
| ✅ | `reda.022.001.01` | Party Modification Request | 146 | 0 | 1 | 0 |
| ✅ | `reda.022.001.02` **latest** | Party Modification Request | 158 | 0 | 1 | 0 |
| ✅ | `reda.023.001.01` **latest** | Securities Account Modification Request | 34 | 0 | 1 | 0 |
| ✅ | `reda.024.001.01` **latest** | Collateral Value Creation Request | 136 | 4 | 2 | 0 |
| ✅ | `reda.025.001.01` **latest** | Eligible Securities Creation Request | 97 | 4 | 2 | 0 |
| ✅ | `reda.026.001.01` **latest** | Eligible Counterpart CSD Creation Request | 225 | 0 | 1 | 0 |
| ✅ | `reda.027.001.01` **latest** | Close Link Creation Request | 160 | 4 | 2 | 0 |
| ✅ | `reda.028.001.01` **latest** | Collateral Data Status Advice | 54 | 8 | 2 | 0 |
| ✅ | `reda.029.001.01` **latest** | Security Maintenance Status Advice | 74 | 7 | 2 | 0 |
| ✅ | `reda.030.001.01` **latest** | Security Deletion Status Advice | 74 | 7 | 2 | 0 |
| ✅ | `reda.031.001.01` **latest** | Party Deletion Request | 52 | 0 | 1 | 0 |
| ✅ | `reda.032.001.01` **latest** | Securities Account Deletion Request | 15 | 0 | 1 | 0 |
| ✅ | `reda.033.001.01` **latest** | Securities Audit Trail Query | 35 | 4 | 2 | 0 |
| ✅ | `reda.034.001.01` **latest** | Securities Audit Trail Report | 68 | 4 | 2 | 0 |
| ✅ | `reda.035.001.01` **latest** | Securities Account Activity Advice | 31 | 0 | 1 | 0 |
| ✅ | `reda.036.001.01` **latest** | Securities Account Audit Trail Query | 28 | 0 | 1 | 0 |
| ✅ | `reda.037.001.01` **latest** | Securities Account Audit Trail Report | 61 | 0 | 1 | 0 |
| ✅ | `reda.041.001.01` | Party Activity Advice | 243 | 0 | 1 | 0 |
| ✅ | `reda.041.001.02` **latest** | Party Activity Advice | 261 | 0 | 1 | 0 |
| ✅ | `reda.042.001.01` **latest** | Party Audit Trail Query | 65 | 0 | 1 | 0 |
| ✅ | `reda.043.001.01` | Party Audit Trail Report | 275 | 0 | 1 | 0 |
| ✅ | `reda.043.001.02` **latest** | Party Audit Trail Report | 298 | 0 | 1 | 0 |
| ✅ | `reda.044.001.01` **latest** | Eligible Counterpart CSD Status Advice | 21 | 1 | 1 | 0 |
| ✅ | `reda.045.001.01` **latest** | Security CSD Link Creation Request | 266 | 7 | 2 | 0 |
| ✅ | `reda.046.001.01` **latest** | Security CSD Link Maintenance Request | 177 | 4 | 2 | 0 |
| ✅ | `reda.047.001.01` **latest** | Security CSD Link Status Advice | 183 | 5 | 2 | 0 |
| ✅ | `reda.049.001.01` **latest** | Account Link Creation Request | 70 | 3 | 1 | 0 |
| ✅ | `reda.050.001.01` **latest** | Account Link Maintenance Request | 66 | 3 | 1 | 0 |
| ✅ | `reda.051.001.01` **latest** | Account Link Status Advice | 73 | 4 | 1 | 0 |
| ✅ | `reda.056.001.01` **latest** | Standing Settlement Instruction | 324 | 9 | 1 | 0 |
| ✅ | `reda.057.001.01` **latest** | Standing Settlement Instruction Deletion | 56 | 0 | 1 | 0 |
| ✅ | `reda.058.001.01` **latest** | Standing Settlement Instruction Status Advice | 130 | 0 | 1 | 0 |
| ✅ | `reda.059.001.01` **latest** | Standing Settlement Instruction Cancellation | 58 | 0 | 1 | 0 |
| ✅ | `reda.060.001.01` | Netting Cut Off Reference Data Update Request | 117 | 0 | 1 | 0 |
| ✅ | `reda.060.001.02` **latest** | Netting Cut Off Reference Data Update Request | 117 | 0 | 1 | 0 |
| ✅ | `reda.061.001.01` | Netting Cut Off Reference Data Report | 154 | 0 | 1 | 0 |
| ✅ | `reda.061.001.02` **latest** | Netting Cut Off Reference Data Report | 154 | 0 | 1 | 0 |
| ✅ | `reda.064.001.02` **latest** | Calendar Query | 29 | 0 | 1 | 0 |
| ✅ | `reda.065.001.02` **latest** | Calendar Report | 59 | 0 | 1 | 0 |
| ✅ | `reda.066.001.01` | Request To Pay Creditor Enrolment Request | 491 | 0 | 1 | 0 |
| ✅ | `reda.066.001.02` **latest** | Request To Pay Creditor Enrolment Request | 521 | 0 | 1 | 0 |
| ✅ | `reda.067.001.01` | Request To Pay Creditor Enrolment Amendment Request | 768 | 1 | 2 | 0 |
| ✅ | `reda.067.001.02` **latest** | Request To Pay Creditor Enrolment Amendment Request | 816 | 1 | 2 | 0 |
| ✅ | `reda.068.001.01` | Request To Pay Creditor Enrolment Cancellation Request | 495 | 1 | 2 | 0 |
| ✅ | `reda.068.001.02` **latest** | Request To Pay Creditor Enrolment Cancellation Request | 528 | 1 | 2 | 0 |
| ✅ | `reda.069.001.01` | Request To Pay Creditor Enrolment Status Report | 506 | 2 | 2 | 0 |
| ✅ | `reda.069.001.02` **latest** | Request To Pay Creditor Enrolment Status Report | 539 | 2 | 2 | 0 |
| ✅ | `reda.070.001.01` | Request To Pay Debtor Activation Request | 685 | 0 | 1 | 0 |
| ✅ | `reda.070.001.02` **latest** | Request To Pay Debtor Activation Request | 732 | 0 | 1 | 0 |
| ✅ | `reda.071.001.01` | Request To Pay Debtor Activation Amendment Request | 1,264 | 1 | 2 | 0 |
| ✅ | `reda.071.001.02` **latest** | Request To Pay Debtor Activation Amendment Request | 1,351 | 1 | 2 | 0 |
| ✅ | `reda.072.001.01` | Request To Pay Debtor Activation Cancellation Request | 796 | 1 | 2 | 0 |
| ✅ | `reda.072.001.02` **latest** | Request To Pay Debtor Activation Cancellation Request | 851 | 1 | 2 | 0 |
| ✅ | `reda.073.001.01` | Request To Pay Debtor Activation Status Report | 807 | 2 | 2 | 0 |
| ✅ | `reda.073.001.02` **latest** | Request To Pay Debtor Activation Status Report | 862 | 2 | 2 | 0 |
| ✅ | `reda.074.001.01` **latest** | Triparty Collateral Unilateral Removal Request | 245 | 9 | 1 | 0 |
| ✅ | `reda.075.001.01` **latest** | Eligible Securities Deletion Request | 97 | 4 | 2 | 0 |
| ✅ | `reda.077.001.01` **latest** | Close Link Deletion Request | 160 | 4 | 2 | 0 |

[All areas](../MessageCoverage.md)
