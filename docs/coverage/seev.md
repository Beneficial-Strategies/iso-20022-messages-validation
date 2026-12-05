# seev: Securities Events

432 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `seev.001.001.02` | Meeting Notification | 517 | 2 | 3 | 0 |
| ✅ | `seev.001.001.03` | Meeting Notification | 552 | 2 | 6 | 0 |
| ✅ | `seev.001.001.04` | Meeting Notification | 561 | 2 | 6 | 0 |
| ✅ | `seev.001.001.05` | Meeting Notification | 704 | 6 | 9 | 0 |
| ✅ | `seev.001.001.06` | Meeting Notification | 769 | 10 | 7 | 0 |
| ✅ | `seev.001.001.07` | Meeting Notification | 770 | 10 | 7 | 0 |
| ✅ | `seev.001.001.08` | Meeting Notification | 800 | 9 | 7 | 0 |
| ✅ | `seev.001.001.09` | Meeting Notification | 829 | 9 | 8 | 0 |
| ✅ | `seev.001.001.10` | Meeting Notification | 858 | 13 | 8 | 0 |
| ✅ | `seev.001.001.11` | Meeting Notification | 858 | 13 | 8 | 0 |
| ✅ | `seev.001.001.12` | Meeting Notification | 878 | 14 | 8 | 0 |
| ✅ | `seev.001.001.13` **latest** | Meeting Notification | 884 | 14 | 10 | 0 |
| ✅ | `seev.002.001.02` | Meeting Cancellation | 132 | 0 | 5 | 0 |
| ✅ | `seev.002.001.03` | Meeting Cancellation | 143 | 0 | 5 | 0 |
| ✅ | `seev.002.001.04` | Meeting Cancellation | 147 | 0 | 5 | 0 |
| ✅ | `seev.002.001.05` | Meeting Cancellation | 125 | 4 | 5 | 0 |
| ✅ | `seev.002.001.06` | Meeting Cancellation | 227 | 5 | 4 | 0 |
| ✅ | `seev.002.001.07` | Meeting Cancellation | 242 | 5 | 4 | 0 |
| ✅ | `seev.002.001.08` | Meeting Cancellation | 244 | 5 | 4 | 0 |
| ✅ | `seev.002.001.09` | Meeting Cancellation | 253 | 8 | 4 | 0 |
| ✅ | `seev.002.001.10` **latest** | Meeting Cancellation | 258 | 8 | 4 | 0 |
| ✅ | `seev.003.001.02` | Meeting Entitlement Notification | 129 | 0 | 1 | 0 |
| ✅ | `seev.003.001.03` | Meeting Entitlement Notification | 136 | 0 | 1 | 0 |
| ✅ | `seev.003.001.04` | Meeting Entitlement Notification | 154 | 0 | 1 | 0 |
| ✅ | `seev.003.001.05` | Meeting Entitlement Notification | 136 | 4 | 4 | 0 |
| ✅ | `seev.003.001.06` | Meeting Entitlement Notification | 379 | 6 | 3 | 0 |
| ✅ | `seev.003.001.07` | Meeting Entitlement Notification | 408 | 6 | 3 | 0 |
| ✅ | `seev.003.001.08` | Meeting Entitlement Notification | 410 | 6 | 3 | 0 |
| ✅ | `seev.003.001.09` | Meeting Entitlement Notification | 419 | 9 | 3 | 0 |
| ✅ | `seev.003.001.10` **latest** | Meeting Entitlement Notification | 424 | 9 | 3 | 0 |
| ✅ | `seev.004.001.02` | Meeting Instruction | 334 | 3 | 2 | 0 |
| ✅ | `seev.004.001.03` | Meeting Instruction | 344 | 4 | 2 | 0 |
| ✅ | `seev.004.001.04` | Meeting Instruction | 348 | 4 | 2 | 0 |
| ✅ | `seev.004.001.05` | Meeting Instruction | 338 | 8 | 5 | 0 |
| ✅ | `seev.004.001.06` | Meeting Instruction | 750 | 10 | 4 | 0 |
| ✅ | `seev.004.001.07` | Meeting Instruction | 771 | 9 | 3 | 0 |
| ✅ | `seev.004.001.08` | Meeting Instruction | 773 | 9 | 3 | 0 |
| ✅ | `seev.004.001.09` | Meeting Instruction | 795 | 12 | 3 | 0 |
| ✅ | `seev.004.001.10` | Meeting Instruction | 801 | 13 | 3 | 0 |
| ✅ | `seev.004.001.11` **latest** | Meeting Instruction | 834 | 13 | 4 | 0 |
| ✅ | `seev.005.001.02` | Meeting Instruction Cancellation Request | 127 | 0 | 3 | 0 |
| ✅ | `seev.005.001.03` | Meeting Instruction Cancellation Request | 135 | 1 | 2 | 0 |
| ✅ | `seev.005.001.04` | Meeting Instruction Cancellation Request | 139 | 1 | 2 | 0 |
| ✅ | `seev.005.001.05` | Meeting Instruction Cancellation Request | 122 | 5 | 5 | 0 |
| ✅ | `seev.005.001.06` | Meeting Instruction Cancellation Request | 218 | 5 | 4 | 0 |
| ✅ | `seev.005.001.07` | Meeting Instruction Cancellation Request | 233 | 5 | 4 | 0 |
| ✅ | `seev.005.001.08` | Meeting Instruction Cancellation Request | 237 | 5 | 4 | 0 |
| ✅ | `seev.005.001.09` | Meeting Instruction Cancellation Request | 246 | 8 | 4 | 0 |
| ✅ | `seev.005.001.10` **latest** | Meeting Instruction Cancellation Request | 251 | 8 | 4 | 0 |
| ✅ | `seev.006.001.02` | Meeting Instruction Status | 103 | 3 | 0 | 0 |
| ✅ | `seev.006.001.03` | Meeting Instruction Status | 127 | 3 | 0 | 0 |
| ✅ | `seev.006.001.04` | Meeting Instruction Status | 131 | 3 | 0 | 0 |
| ✅ | `seev.006.001.05` | Meeting Instruction Status | 107 | 7 | 2 | 0 |
| ✅ | `seev.006.001.06` | Meeting Instruction Status | 396 | 6 | 2 | 0 |
| ✅ | `seev.006.001.07` | Meeting Instruction Status | 371 | 6 | 2 | 0 |
| ✅ | `seev.006.001.08` | Meeting Instruction Status | 373 | 6 | 2 | 0 |
| ✅ | `seev.006.001.09` | Meeting Instruction Status | 461 | 10 | 2 | 0 |
| ✅ | `seev.006.001.10` | Meeting Instruction Status | 471 | 14 | 2 | 0 |
| ✅ | `seev.006.001.11` | Meeting Instruction Status | 479 | 17 | 4 | 0 |
| ✅ | `seev.006.001.12` **latest** | Meeting Instruction Status | 479 | 17 | 2 | 0 |
| ✅ | `seev.007.001.02` | Meeting Vote Execution Confirmation | 120 | 1 | 1 | 0 |
| ✅ | `seev.007.001.03` | Meeting Vote Execution Confirmation | 127 | 1 | 1 | 0 |
| ✅ | `seev.007.001.04` | Meeting Vote Execution Confirmation | 131 | 1 | 1 | 0 |
| ✅ | `seev.007.001.05` | Meeting Vote Execution Confirmation | 112 | 5 | 3 | 0 |
| ✅ | `seev.007.001.06` | Meeting Vote Execution Confirmation | 343 | 5 | 3 | 0 |
| ✅ | `seev.007.001.07` | Meeting Vote Execution Confirmation | 365 | 5 | 3 | 0 |
| ✅ | `seev.007.001.08` | Meeting Vote Execution Confirmation | 367 | 5 | 3 | 0 |
| ✅ | `seev.007.001.09` | Meeting Vote Execution Confirmation | 378 | 5 | 3 | 0 |
| ✅ | `seev.007.001.10` | Meeting Vote Execution Confirmation | 378 | 5 | 3 | 0 |
| ✅ | `seev.007.001.11` | Meeting Vote Execution Confirmation | 379 | 6 | 3 | 0 |
| ✅ | `seev.007.001.12` **latest** | Meeting Vote Execution Confirmation | 379 | 6 | 3 | 0 |
| ✅ | `seev.008.001.02` | Meeting Result Dissemination | 145 | 0 | 1 | 0 |
| ✅ | `seev.008.001.03` | Meeting Result Dissemination | 152 | 0 | 1 | 0 |
| ✅ | `seev.008.001.04` | Meeting Result Dissemination | 156 | 0 | 1 | 0 |
| ✅ | `seev.008.001.05` | Meeting Result Dissemination | 146 | 4 | 4 | 0 |
| ✅ | `seev.008.001.06` | Meeting Result Dissemination | 309 | 6 | 3 | 0 |
| ✅ | `seev.008.001.07` | Meeting Result Dissemination | 325 | 6 | 3 | 0 |
| ✅ | `seev.008.001.08` | Meeting Result Dissemination | 346 | 9 | 3 | 0 |
| ✅ | `seev.008.001.09` | Meeting Result Dissemination | 346 | 9 | 3 | 0 |
| ✅ | `seev.008.001.10` **latest** | Meeting Result Dissemination | 352 | 10 | 3 | 0 |
| ✅ | `seev.009.001.01` | Agent CA Notification Advice | 2,758 | 2 | 1 | 0 |
| ✅ | `seev.009.001.02` | Agent CA Notification Advice | 3,762 | 71 | 28 | 0 |
| ✅ | `seev.009.001.03` **latest** | Agent CA Notification Advice | 3,634 | 68 | 29 | 0 |
| ✅ | `seev.010.001.01` **latest** | Agent CA Notification Cancellation Request | 2,662 | 1 | 1 | 0 |
| ✅ | `seev.011.001.01` | Agent CA Notification Status Advice | 169 | 2 | 0 | 0 |
| ✅ | `seev.011.001.02` | Agent CA Notification Status Advice | 154 | 4 | 2 | 0 |
| ✅ | `seev.011.001.03` | Agent CA Notification Status Advice | 161 | 4 | 2 | 0 |
| ✅ | `seev.011.001.04` **latest** | Agent CA Notification Status Advice | 185 | 4 | 2 | 0 |
| ✅ | `seev.012.001.01` **latest** | Agent CA Election Advice | 421 | 1 | 4 | 0 |
| ✅ | `seev.013.001.01` **latest** | Agent CA Election Amendment Request | 188 | 0 | 1 | 0 |
| ✅ | `seev.014.001.01` **latest** | Agent CA Election Cancellation Request | 240 | 0 | 1 | 0 |
| ✅ | `seev.015.001.01` **latest** | Agent CA Election Status Advice | 163 | 3 | 1 | 0 |
| ✅ | `seev.016.001.01` **latest** | Agent CA Distribution Breakdown Advice | 169 | 0 | 1 | 0 |
| ✅ | `seev.017.001.01` **latest** | Agent CA Global Distribution Authorisation Request | 238 | 1 | 1 | 0 |
| ✅ | `seev.018.001.01` **latest** | Agent CA Global Distribution Status Advice | 136 | 0 | 1 | 0 |
| ✅ | `seev.019.001.01` **latest** | Agent CA Movement Instruction | 380 | 0 | 3 | 0 |
| ✅ | `seev.020.001.01` **latest** | Agent CA Movement Cancellation Request | 381 | 0 | 1 | 0 |
| ✅ | `seev.021.001.01` **latest** | Agent CA Movement Confirmation | 219 | 0 | 1 | 0 |
| ✅ | `seev.022.001.01` **latest** | Agent CA Movement Status Advice | 199 | 2 | 1 | 0 |
| ✅ | `seev.023.001.01` **latest** | Agent CA Information Advice | 282 | 0 | 1 | 0 |
| ✅ | `seev.024.001.01` **latest** | Agent CA Information Status Advice | 172 | 0 | 0 | 0 |
| ✅ | `seev.025.001.01` **latest** | Agent CA Standing Instruction Request | 192 | 0 | 0 | 0 |
| ✅ | `seev.026.001.01` **latest** | Agent CA Standing Instruction Cancellation Request | 167 | 0 | 0 | 0 |
| ✅ | `seev.027.001.01` **latest** | Agent CA Standing Instruction Status Advice | 124 | 2 | 0 | 0 |
| ✅ | `seev.028.001.01` **latest** | Agent CA Deactivation Instruction | 99 | 0 | 1 | 0 |
| ✅ | `seev.029.001.01` **latest** | Agent CA Deactivation Cancellation Request | 102 | 0 | 1 | 0 |
| ✅ | `seev.030.001.01` **latest** | Agent CA Deactivation Status Advice | 148 | 2 | 1 | 0 |
| ✅ | `seev.031.001.01` | Corporate Action Notification | 3,951 | 42 | 39 | 0 |
| ✅ | `seev.031.001.02` | Corporate Action Notification | 3,994 | 68 | 42 | 0 |
| ✅ | `seev.031.001.03` | Corporate Action Notification | 4,168 | 71 | 47 | 0 |
| ✅ | `seev.031.001.04` | Corporate Action Notification | 4,285 | 74 | 48 | 0 |
| ✅ | `seev.031.001.05` | Corporate Action Notification | 4,474 | 77 | 48 | 0 |
| ✅ | `seev.031.001.06` | Corporate Action Notification | 4,434 | 58 | 34 | 0 |
| ✅ | `seev.031.001.07` | Corporate Action Notification | 4,431 | 58 | 34 | 0 |
| ✅ | `seev.031.001.08` | Corporate Action Notification | 4,460 | 65 | 33 | 0 |
| ✅ | `seev.031.001.09` | Corporate Action Notification | 4,537 | 65 | 33 | 0 |
| ✅ | `seev.031.001.10` | Corporate Action Notification | 4,539 | 65 | 33 | 0 |
| ✅ | `seev.031.001.11` | Corporate Action Notification | 4,621 | 66 | 33 | 0 |
| ✅ | `seev.031.001.12` | Corporate Action Notification | 4,895 | 89 | 33 | 0 |
| ✅ | `seev.031.001.13` | Corporate Action Notification | 4,855 | 95 | 33 | 0 |
| ✅ | `seev.031.001.14` | Corporate Action Notification | 4,813 | 95 | 33 | 0 |
| ✅ | `seev.031.001.15` | Corporate Action Notification | 4,946 | 102 | 34 | 0 |
| ✅ | `seev.031.001.16` **latest** | Corporate Action Notification | 4,802 | 95 | 34 | 0 |
| ✅ | `seev.031.002.06` | Corporate Action Notification002 | 4,421 | 58 | 34 | 0 |
| ✅ | `seev.031.002.07` | Corporate Action Notification002 | 4,418 | 58 | 34 | 0 |
| ✅ | `seev.031.002.08` | Corporate Action Notification002 | 4,447 | 65 | 33 | 0 |
| ✅ | `seev.031.002.09` | Corporate Action Notification002 | 4,500 | 65 | 33 | 0 |
| ✅ | `seev.031.002.10` | Corporate Action Notification002 | 4,503 | 65 | 33 | 0 |
| ✅ | `seev.031.002.11` | Corporate Action Notification002 | 4,586 | 66 | 33 | 0 |
| ✅ | `seev.031.002.12` | Corporate Action Notification002 | 4,863 | 89 | 33 | 0 |
| ✅ | `seev.031.002.13` | Corporate Action Notification002 | 4,823 | 95 | 33 | 0 |
| ✅ | `seev.031.002.14` | Corporate Action Notification002 | 4,776 | 95 | 33 | 0 |
| ✅ | `seev.031.002.15` **latest** | Corporate Action Notification002 | 4,909 | 102 | 34 | 0 |
| ✅ | `seev.032.001.01` | Corporate Action Event Processing Status Advice | 123 | 4 | 3 | 0 |
| ✅ | `seev.032.001.02` | Corporate Action Event Processing Status Advice | 73 | 4 | 4 | 0 |
| ✅ | `seev.032.001.03` | Corporate Action Event Processing Status Advice | 73 | 4 | 5 | 0 |
| ✅ | `seev.032.001.04` | Corporate Action Event Processing Status Advice | 73 | 4 | 5 | 0 |
| ✅ | `seev.032.001.05` | Corporate Action Event Processing Status Advice | 70 | 1 | 3 | 0 |
| ✅ | `seev.032.001.06` | Corporate Action Event Processing Status Advice | 70 | 1 | 3 | 0 |
| ✅ | `seev.032.001.07` | Corporate Action Event Processing Status Advice | 70 | 1 | 3 | 0 |
| ✅ | `seev.032.001.08` | Corporate Action Event Processing Status Advice | 70 | 1 | 3 | 0 |
| ✅ | `seev.032.001.09` **latest** | Corporate Action Event Processing Status Advice | 77 | 2 | 3 | 0 |
| ✅ | `seev.032.002.05` | Corporate Action Event Processing Status Advice002 | 81 | 1 | 3 | 0 |
| ✅ | `seev.032.002.06` | Corporate Action Event Processing Status Advice002 | 81 | 1 | 3 | 0 |
| ✅ | `seev.032.002.07` | Corporate Action Event Processing Status Advice002 | 81 | 1 | 3 | 0 |
| ✅ | `seev.032.002.08` | Corporate Action Event Processing Status Advice002 | 81 | 1 | 3 | 0 |
| ✅ | `seev.032.002.09` **latest** | Corporate Action Event Processing Status Advice002 | 88 | 2 | 3 | 0 |
| ✅ | `seev.033.001.01` | Corporate Action Instruction | 1,051 | 13 | 14 | 1 |
| ✅ | `seev.033.001.02` | Corporate Action Instruction | 1,005 | 21 | 16 | 0 |
| ✅ | `seev.033.001.03` | Corporate Action Instruction | 988 | 21 | 16 | 0 |
| ✅ | `seev.033.001.04` | Corporate Action Instruction | 988 | 21 | 16 | 0 |
| ✅ | `seev.033.001.05` | Corporate Action Instruction | 1,043 | 21 | 16 | 0 |
| ✅ | `seev.033.001.06` | Corporate Action Instruction | 971 | 11 | 14 | 0 |
| ✅ | `seev.033.001.07` | Corporate Action Instruction | 976 | 11 | 14 | 0 |
| ✅ | `seev.033.001.08` | Corporate Action Instruction | 976 | 11 | 14 | 0 |
| ✅ | `seev.033.001.09` | Corporate Action Instruction | 998 | 11 | 14 | 0 |
| ✅ | `seev.033.001.10` | Corporate Action Instruction | 1,006 | 10 | 14 | 0 |
| ✅ | `seev.033.001.11` | Corporate Action Instruction | 1,021 | 11 | 14 | 0 |
| ✅ | `seev.033.001.12` | Corporate Action Instruction | 1,118 | 14 | 14 | 0 |
| ✅ | `seev.033.001.13` | Corporate Action Instruction | 1,138 | 14 | 13 | 0 |
| ✅ | `seev.033.001.14` **latest** | Corporate Action Instruction | 1,143 | 14 | 13 | 0 |
| ✅ | `seev.033.002.06` | Corporate Action Instruction002 | 991 | 11 | 14 | 0 |
| ✅ | `seev.033.002.07` | Corporate Action Instruction002 | 996 | 11 | 14 | 0 |
| ✅ | `seev.033.002.08` | Corporate Action Instruction002 | 996 | 11 | 14 | 0 |
| ✅ | `seev.033.002.09` | Corporate Action Instruction002 | 1,019 | 11 | 14 | 0 |
| ✅ | `seev.033.002.10` | Corporate Action Instruction002 | 1,027 | 10 | 14 | 0 |
| ✅ | `seev.033.002.11` | Corporate Action Instruction002 | 1,042 | 11 | 14 | 0 |
| ✅ | `seev.033.002.12` | Corporate Action Instruction002 | 1,140 | 14 | 14 | 0 |
| ✅ | `seev.033.002.13` **latest** | Corporate Action Instruction002 | 1,164 | 14 | 13 | 0 |
| ✅ | `seev.034.001.01` | Corporate Action Instruction Status Advice | 314 | 8 | 7 | 0 |
| ✅ | `seev.034.001.02` | Corporate Action Instruction Status Advice | 266 | 12 | 8 | 0 |
| ✅ | `seev.034.001.03` | Corporate Action Instruction Status Advice | 266 | 12 | 9 | 0 |
| ✅ | `seev.034.001.04` | Corporate Action Instruction Status Advice | 266 | 12 | 9 | 0 |
| ✅ | `seev.034.001.05` | Corporate Action Instruction Status Advice | 266 | 12 | 9 | 0 |
| ✅ | `seev.034.001.06` | Corporate Action Instruction Status Advice | 266 | 12 | 9 | 0 |
| ✅ | `seev.034.001.07` | Corporate Action Instruction Status Advice | 245 | 6 | 6 | 0 |
| ✅ | `seev.034.001.08` | Corporate Action Instruction Status Advice | 245 | 6 | 6 | 0 |
| ✅ | `seev.034.001.09` | Corporate Action Instruction Status Advice | 248 | 8 | 6 | 0 |
| ✅ | `seev.034.001.10` | Corporate Action Instruction Status Advice | 267 | 8 | 6 | 0 |
| ✅ | `seev.034.001.11` | Corporate Action Instruction Status Advice | 267 | 8 | 6 | 0 |
| ✅ | `seev.034.001.12` | Corporate Action Instruction Status Advice | 269 | 9 | 6 | 0 |
| ✅ | `seev.034.001.13` | Corporate Action Instruction Status Advice | 302 | 12 | 6 | 0 |
| ✅ | `seev.034.001.14` | Corporate Action Instruction Status Advice | 311 | 14 | 6 | 0 |
| ✅ | `seev.034.001.15` | Corporate Action Instruction Status Advice | 414 | 16 | 6 | 0 |
| ✅ | `seev.034.001.16` **latest** | Corporate Action Instruction Status Advice | 469 | 22 | 6 | 0 |
| ✅ | `seev.034.002.07` | Corporate Action Instruction Status Advice002 | 266 | 6 | 6 | 0 |
| ✅ | `seev.034.002.08` | Corporate Action Instruction Status Advice002 | 266 | 6 | 6 | 0 |
| ✅ | `seev.034.002.09` | Corporate Action Instruction Status Advice002 | 269 | 8 | 6 | 0 |
| ✅ | `seev.034.002.10` | Corporate Action Instruction Status Advice002 | 288 | 8 | 6 | 0 |
| ✅ | `seev.034.002.11` | Corporate Action Instruction Status Advice002 | 288 | 8 | 6 | 0 |
| ✅ | `seev.034.002.12` | Corporate Action Instruction Status Advice002 | 290 | 9 | 6 | 0 |
| ✅ | `seev.034.002.13` | Corporate Action Instruction Status Advice002 | 324 | 12 | 6 | 0 |
| ✅ | `seev.034.002.14` | Corporate Action Instruction Status Advice002 | 333 | 14 | 6 | 0 |
| ✅ | `seev.034.002.15` **latest** | Corporate Action Instruction Status Advice002 | 443 | 18 | 6 | 0 |
| ✅ | `seev.035.001.01` | Corporate Action Movement Preliminary Advice | 2,728 | 23 | 19 | 0 |
| ✅ | `seev.035.001.02` | Corporate Action Movement Preliminary Advice | 2,762 | 46 | 21 | 0 |
| ✅ | `seev.035.001.03` | Corporate Action Movement Preliminary Advice | 2,855 | 48 | 24 | 0 |
| ✅ | `seev.035.001.04` | Corporate Action Movement Preliminary Advice | 2,956 | 49 | 24 | 0 |
| ✅ | `seev.035.001.05` | Corporate Action Movement Preliminary Advice | 3,126 | 51 | 24 | 0 |
| ✅ | `seev.035.001.06` | Corporate Action Movement Preliminary Advice | 3,142 | 51 | 24 | 0 |
| ✅ | `seev.035.001.07` | Corporate Action Movement Preliminary Advice | 3,108 | 36 | 21 | 0 |
| ✅ | `seev.035.001.08` | Corporate Action Movement Preliminary Advice | 3,105 | 36 | 21 | 0 |
| ✅ | `seev.035.001.09` | Corporate Action Movement Preliminary Advice | 3,147 | 43 | 21 | 0 |
| ✅ | `seev.035.001.10` | Corporate Action Movement Preliminary Advice | 3,223 | 43 | 21 | 0 |
| ✅ | `seev.035.001.11` | Corporate Action Movement Preliminary Advice | 3,223 | 43 | 21 | 0 |
| ✅ | `seev.035.001.12` | Corporate Action Movement Preliminary Advice | 3,215 | 44 | 21 | 0 |
| ✅ | `seev.035.001.13` | Corporate Action Movement Preliminary Advice | 3,396 | 49 | 21 | 0 |
| ✅ | `seev.035.001.14` | Corporate Action Movement Preliminary Advice | 3,407 | 52 | 22 | 0 |
| ✅ | `seev.035.001.15` | Corporate Action Movement Preliminary Advice | 3,374 | 52 | 22 | 0 |
| ✅ | `seev.035.001.16` | Corporate Action Movement Preliminary Advice | 3,443 | 57 | 25 | 0 |
| ✅ | `seev.035.001.17` **latest** | Corporate Action Movement Preliminary Advice | 3,277 | 55 | 26 | 0 |
| ✅ | `seev.035.002.07` | Corporate Action Movement Preliminary Advice002 | 3,087 | 36 | 21 | 0 |
| ✅ | `seev.035.002.08` | Corporate Action Movement Preliminary Advice002 | 3,084 | 36 | 21 | 0 |
| ✅ | `seev.035.002.09` | Corporate Action Movement Preliminary Advice002 | 3,126 | 43 | 21 | 0 |
| ✅ | `seev.035.002.10` | Corporate Action Movement Preliminary Advice002 | 3,178 | 43 | 21 | 0 |
| ✅ | `seev.035.002.11` | Corporate Action Movement Preliminary Advice002 | 3,178 | 43 | 21 | 0 |
| ✅ | `seev.035.002.12` | Corporate Action Movement Preliminary Advice002 | 3,170 | 44 | 21 | 0 |
| ✅ | `seev.035.002.13` | Corporate Action Movement Preliminary Advice002 | 3,352 | 49 | 21 | 0 |
| ✅ | `seev.035.002.14` | Corporate Action Movement Preliminary Advice002 | 3,363 | 52 | 22 | 0 |
| ✅ | `seev.035.002.15` | Corporate Action Movement Preliminary Advice002 | 3,330 | 52 | 22 | 0 |
| ✅ | `seev.035.002.16` **latest** | Corporate Action Movement Preliminary Advice002 | 3,397 | 57 | 25 | 0 |
| ✅ | `seev.036.001.01` | Corporate Action Movement Confirmation | 2,268 | 39 | 31 | 0 |
| ✅ | `seev.036.001.02` | Corporate Action Movement Confirmation | 2,308 | 57 | 32 | 0 |
| ✅ | `seev.036.001.03` | Corporate Action Movement Confirmation | 2,382 | 59 | 36 | 0 |
| ✅ | `seev.036.001.04` | Corporate Action Movement Confirmation | 2,469 | 59 | 36 | 0 |
| ✅ | `seev.036.001.05` | Corporate Action Movement Confirmation | 2,618 | 62 | 36 | 0 |
| ✅ | `seev.036.001.06` | Corporate Action Movement Confirmation | 2,626 | 62 | 36 | 0 |
| ✅ | `seev.036.001.07` | Corporate Action Movement Confirmation | 2,569 | 27 | 34 | 0 |
| ✅ | `seev.036.001.08` | Corporate Action Movement Confirmation | 2,568 | 27 | 34 | 0 |
| ✅ | `seev.036.001.09` | Corporate Action Movement Confirmation | 2,574 | 33 | 33 | 0 |
| ✅ | `seev.036.001.10` | Corporate Action Movement Confirmation | 2,586 | 33 | 33 | 0 |
| ✅ | `seev.036.001.11` | Corporate Action Movement Confirmation | 2,588 | 33 | 33 | 0 |
| ✅ | `seev.036.001.12` | Corporate Action Movement Confirmation | 2,581 | 33 | 33 | 0 |
| ✅ | `seev.036.001.13` | Corporate Action Movement Confirmation | 2,744 | 58 | 33 | 0 |
| ✅ | `seev.036.001.14` | Corporate Action Movement Confirmation | 2,666 | 59 | 33 | 0 |
| ✅ | `seev.036.001.15` | Corporate Action Movement Confirmation | 2,678 | 59 | 33 | 0 |
| ✅ | `seev.036.001.16` | Corporate Action Movement Confirmation | 2,754 | 60 | 33 | 0 |
| ✅ | `seev.036.001.17` **latest** | Corporate Action Movement Confirmation | 2,698 | 62 | 32 | 1 |
| ✅ | `seev.036.002.07` | Corporate Action Movement Confirmation002 | 2,516 | 27 | 34 | 0 |
| ✅ | `seev.036.002.08` | Corporate Action Movement Confirmation002 | 2,515 | 27 | 34 | 0 |
| ✅ | `seev.036.002.09` | Corporate Action Movement Confirmation002 | 2,521 | 33 | 33 | 0 |
| ✅ | `seev.036.002.10` | Corporate Action Movement Confirmation002 | 2,533 | 33 | 33 | 0 |
| ✅ | `seev.036.002.11` | Corporate Action Movement Confirmation002 | 2,535 | 33 | 33 | 0 |
| ✅ | `seev.036.002.12` | Corporate Action Movement Confirmation002 | 2,528 | 33 | 33 | 0 |
| ✅ | `seev.036.002.13` | Corporate Action Movement Confirmation002 | 2,698 | 58 | 33 | 0 |
| ✅ | `seev.036.002.14` | Corporate Action Movement Confirmation002 | 2,620 | 59 | 33 | 0 |
| ✅ | `seev.036.002.15` | Corporate Action Movement Confirmation002 | 2,633 | 59 | 33 | 0 |
| ✅ | `seev.036.002.16` **latest** | Corporate Action Movement Confirmation002 | 2,708 | 60 | 33 | 0 |
| ✅ | `seev.037.001.01` | Corporate Action Movement Reversal Advice | 365 | 7 | 9 | 0 |
| ✅ | `seev.037.001.02` | Corporate Action Movement Reversal Advice | 319 | 15 | 11 | 0 |
| ✅ | `seev.037.001.03` | Corporate Action Movement Reversal Advice | 327 | 15 | 12 | 0 |
| ✅ | `seev.037.001.04` | Corporate Action Movement Reversal Advice | 334 | 15 | 12 | 0 |
| ✅ | `seev.037.001.05` | Corporate Action Movement Reversal Advice | 374 | 15 | 12 | 0 |
| ✅ | `seev.037.001.06` | Corporate Action Movement Reversal Advice | 382 | 15 | 12 | 0 |
| ✅ | `seev.037.001.07` | Corporate Action Movement Reversal Advice | 371 | 9 | 10 | 2 |
| ✅ | `seev.037.001.08` | Corporate Action Movement Reversal Advice | 371 | 9 | 10 | 2 |
| ✅ | `seev.037.001.09` | Corporate Action Movement Reversal Advice | 371 | 9 | 7 | 0 |
| ✅ | `seev.037.001.10` | Corporate Action Movement Reversal Advice | 371 | 9 | 7 | 0 |
| ✅ | `seev.037.001.11` | Corporate Action Movement Reversal Advice | 373 | 9 | 7 | 0 |
| ✅ | `seev.037.001.12` | Corporate Action Movement Reversal Advice | 373 | 9 | 7 | 0 |
| ✅ | `seev.037.001.13` | Corporate Action Movement Reversal Advice | 387 | 13 | 7 | 0 |
| ✅ | `seev.037.001.14` | Corporate Action Movement Reversal Advice | 359 | 13 | 7 | 0 |
| ✅ | `seev.037.001.15` | Corporate Action Movement Reversal Advice | 375 | 13 | 7 | 0 |
| ✅ | `seev.037.001.16` | Corporate Action Movement Reversal Advice | 386 | 13 | 7 | 0 |
| ✅ | `seev.037.001.17` **latest** | Corporate Action Movement Reversal Advice | 387 | 13 | 7 | 0 |
| ✅ | `seev.037.002.07` | Corporate Action Movement Reversal Advice002 | 369 | 9 | 10 | 2 |
| ✅ | `seev.037.002.08` | Corporate Action Movement Reversal Advice002 | 369 | 9 | 10 | 2 |
| ✅ | `seev.037.002.09` | Corporate Action Movement Reversal Advice002 | 369 | 9 | 7 | 0 |
| ✅ | `seev.037.002.10` | Corporate Action Movement Reversal Advice002 | 369 | 9 | 7 | 0 |
| ✅ | `seev.037.002.11` | Corporate Action Movement Reversal Advice002 | 371 | 9 | 7 | 0 |
| ✅ | `seev.037.002.12` | Corporate Action Movement Reversal Advice002 | 371 | 9 | 7 | 0 |
| ✅ | `seev.037.002.13` | Corporate Action Movement Reversal Advice002 | 386 | 13 | 7 | 0 |
| ✅ | `seev.037.002.14` | Corporate Action Movement Reversal Advice002 | 358 | 13 | 7 | 0 |
| ✅ | `seev.037.002.15` | Corporate Action Movement Reversal Advice002 | 374 | 13 | 7 | 0 |
| ✅ | `seev.037.002.16` **latest** | Corporate Action Movement Reversal Advice002 | 385 | 13 | 7 | 0 |
| ✅ | `seev.038.001.01` | Corporate Action Narrative | 159 | 4 | 2 | 0 |
| ✅ | `seev.038.001.02` | Corporate Action Narrative | 111 | 8 | 4 | 0 |
| ✅ | `seev.038.001.03` | Corporate Action Narrative | 110 | 8 | 5 | 0 |
| ✅ | `seev.038.001.04` | Corporate Action Narrative | 107 | 5 | 3 | 0 |
| ✅ | `seev.038.001.05` | Corporate Action Narrative | 107 | 5 | 3 | 0 |
| ✅ | `seev.038.001.06` | Corporate Action Narrative | 107 | 5 | 3 | 0 |
| ✅ | `seev.038.001.07` | Corporate Action Narrative | 113 | 5 | 3 | 0 |
| ✅ | `seev.038.001.08` | Corporate Action Narrative | 109 | 4 | 3 | 0 |
| ✅ | `seev.038.001.09` **latest** | Corporate Action Narrative | 119 | 7 | 4 | 0 |
| ✅ | `seev.038.002.04` | Corporate Action Narrative002 | 116 | 5 | 3 | 0 |
| ✅ | `seev.038.002.05` | Corporate Action Narrative002 | 116 | 5 | 3 | 0 |
| ✅ | `seev.038.002.06` | Corporate Action Narrative002 | 116 | 5 | 3 | 0 |
| ✅ | `seev.038.002.07` | Corporate Action Narrative002 | 123 | 5 | 3 | 0 |
| ✅ | `seev.038.002.08` | Corporate Action Narrative002 | 119 | 4 | 3 | 0 |
| ✅ | `seev.038.002.09` **latest** | Corporate Action Narrative002 | 129 | 7 | 4 | 0 |
| ✅ | `seev.039.001.01` | Corporate Action Cancellation Advice | 316 | 3 | 1 | 0 |
| ✅ | `seev.039.001.02` | Corporate Action Cancellation Advice | 268 | 7 | 3 | 0 |
| ✅ | `seev.039.001.03` | Corporate Action Cancellation Advice | 268 | 7 | 4 | 0 |
| ✅ | `seev.039.001.04` | Corporate Action Cancellation Advice | 268 | 7 | 4 | 0 |
| ✅ | `seev.039.001.05` | Corporate Action Cancellation Advice | 313 | 7 | 4 | 0 |
| ✅ | `seev.039.001.06` | Corporate Action Cancellation Advice | 310 | 4 | 3 | 0 |
| ✅ | `seev.039.001.07` | Corporate Action Cancellation Advice | 310 | 4 | 3 | 0 |
| ✅ | `seev.039.001.08` | Corporate Action Cancellation Advice | 319 | 4 | 3 | 0 |
| ✅ | `seev.039.001.09` | Corporate Action Cancellation Advice | 319 | 4 | 3 | 0 |
| ✅ | `seev.039.001.10` | Corporate Action Cancellation Advice | 319 | 4 | 3 | 0 |
| ✅ | `seev.039.001.11` | Corporate Action Cancellation Advice | 319 | 4 | 3 | 0 |
| ✅ | `seev.039.001.12` | Corporate Action Cancellation Advice | 311 | 4 | 3 | 0 |
| ✅ | `seev.039.001.13` **latest** | Corporate Action Cancellation Advice | 322 | 7 | 4 | 0 |
| ✅ | `seev.039.002.06` | Corporate Action Cancellation Advice002 | 248 | 4 | 3 | 0 |
| ✅ | `seev.039.002.07` | Corporate Action Cancellation Advice002 | 248 | 4 | 3 | 0 |
| ✅ | `seev.039.002.08` | Corporate Action Cancellation Advice002 | 258 | 4 | 3 | 0 |
| ✅ | `seev.039.002.09` | Corporate Action Cancellation Advice002 | 258 | 4 | 3 | 0 |
| ✅ | `seev.039.002.10` | Corporate Action Cancellation Advice002 | 258 | 4 | 3 | 0 |
| ✅ | `seev.039.002.11` | Corporate Action Cancellation Advice002 | 259 | 4 | 3 | 0 |
| ✅ | `seev.039.002.12` | Corporate Action Cancellation Advice002 | 251 | 4 | 3 | 0 |
| ✅ | `seev.039.002.13` **latest** | Corporate Action Cancellation Advice002 | 262 | 7 | 4 | 0 |
| ✅ | `seev.040.001.01` | Corporate Action Instruction Cancellation Request | 174 | 5 | 8 | 0 |
| ✅ | `seev.040.001.02` | Corporate Action Instruction Cancellation Request | 125 | 8 | 9 | 0 |
| ✅ | `seev.040.001.03` | Corporate Action Instruction Cancellation Request | 125 | 8 | 10 | 0 |
| ✅ | `seev.040.001.04` | Corporate Action Instruction Cancellation Request | 125 | 8 | 10 | 0 |
| ✅ | `seev.040.001.05` | Corporate Action Instruction Cancellation Request | 125 | 8 | 10 | 0 |
| ✅ | `seev.040.001.06` | Corporate Action Instruction Cancellation Request | 103 | 4 | 9 | 0 |
| ✅ | `seev.040.001.07` | Corporate Action Instruction Cancellation Request | 103 | 4 | 9 | 0 |
| ✅ | `seev.040.001.08` | Corporate Action Instruction Cancellation Request | 107 | 4 | 9 | 0 |
| ✅ | `seev.040.001.09` | Corporate Action Instruction Cancellation Request | 107 | 4 | 9 | 0 |
| ✅ | `seev.040.001.10` | Corporate Action Instruction Cancellation Request | 108 | 5 | 9 | 0 |
| ✅ | `seev.040.001.11` | Corporate Action Instruction Cancellation Request | 113 | 8 | 9 | 0 |
| ✅ | `seev.040.001.12` | Corporate Action Instruction Cancellation Request | 115 | 8 | 9 | 0 |
| ✅ | `seev.040.001.13` **latest** | Corporate Action Instruction Cancellation Request | 121 | 8 | 9 | 0 |
| ✅ | `seev.040.002.06` | Corporate Action Instruction Cancellation Request002 | 112 | 4 | 9 | 0 |
| ✅ | `seev.040.002.07` | Corporate Action Instruction Cancellation Request002 | 112 | 4 | 9 | 0 |
| ✅ | `seev.040.002.08` | Corporate Action Instruction Cancellation Request002 | 116 | 4 | 9 | 0 |
| ✅ | `seev.040.002.09` | Corporate Action Instruction Cancellation Request002 | 116 | 4 | 9 | 0 |
| ✅ | `seev.040.002.10` | Corporate Action Instruction Cancellation Request002 | 117 | 5 | 9 | 0 |
| ✅ | `seev.040.002.11` | Corporate Action Instruction Cancellation Request002 | 122 | 8 | 9 | 0 |
| ✅ | `seev.040.002.12` | Corporate Action Instruction Cancellation Request002 | 126 | 8 | 9 | 0 |
| ✅ | `seev.040.002.13` **latest** | Corporate Action Instruction Cancellation Request002 | 132 | 8 | 9 | 0 |
| ✅ | `seev.041.001.01` | Corporate Action Instruction Cancellation Request Status Advice | 310 | 8 | 7 | 0 |
| ✅ | `seev.041.001.02` | Corporate Action Instruction Cancellation Request Status Advice | 262 | 12 | 8 | 0 |
| ✅ | `seev.041.001.03` | Corporate Action Instruction Cancellation Request Status Advice | 262 | 12 | 9 | 0 |
| ✅ | `seev.041.001.04` | Corporate Action Instruction Cancellation Request Status Advice | 262 | 12 | 9 | 0 |
| ✅ | `seev.041.001.05` | Corporate Action Instruction Cancellation Request Status Advice | 250 | 12 | 9 | 0 |
| ✅ | `seev.041.001.06` | Corporate Action Instruction Cancellation Request Status Advice | 229 | 6 | 6 | 0 |
| ✅ | `seev.041.001.07` | Corporate Action Instruction Cancellation Request Status Advice | 229 | 6 | 6 | 0 |
| ✅ | `seev.041.001.08` | Corporate Action Instruction Cancellation Request Status Advice | 232 | 8 | 6 | 0 |
| ✅ | `seev.041.001.09` | Corporate Action Instruction Cancellation Request Status Advice | 250 | 8 | 6 | 0 |
| ✅ | `seev.041.001.10` | Corporate Action Instruction Cancellation Request Status Advice | 250 | 8 | 6 | 0 |
| ✅ | `seev.041.001.11` | Corporate Action Instruction Cancellation Request Status Advice | 251 | 9 | 6 | 0 |
| ✅ | `seev.041.001.12` | Corporate Action Instruction Cancellation Request Status Advice | 284 | 12 | 6 | 0 |
| ✅ | `seev.041.001.13` | Corporate Action Instruction Cancellation Request Status Advice | 284 | 12 | 6 | 0 |
| ✅ | `seev.041.001.14` | Corporate Action Instruction Cancellation Request Status Advice | 303 | 13 | 7 | 0 |
| ✅ | `seev.041.001.15` **latest** | Corporate Action Instruction Cancellation Request Status Advice | 307 | 14 | 6 | 0 |
| ✅ | `seev.041.002.06` | Corporate Action Instruction Cancellation Request Status Advice002 | 249 | 6 | 6 | 0 |
| ✅ | `seev.041.002.07` | Corporate Action Instruction Cancellation Request Status Advice002 | 249 | 6 | 6 | 0 |
| ✅ | `seev.041.002.08` | Corporate Action Instruction Cancellation Request Status Advice002 | 252 | 8 | 6 | 0 |
| ✅ | `seev.041.002.09` | Corporate Action Instruction Cancellation Request Status Advice002 | 270 | 8 | 6 | 0 |
| ✅ | `seev.041.002.10` | Corporate Action Instruction Cancellation Request Status Advice002 | 270 | 8 | 6 | 0 |
| ✅ | `seev.041.002.11` | Corporate Action Instruction Cancellation Request Status Advice002 | 271 | 9 | 6 | 0 |
| ✅ | `seev.041.002.12` | Corporate Action Instruction Cancellation Request Status Advice002 | 305 | 12 | 6 | 0 |
| ✅ | `seev.041.002.13` | Corporate Action Instruction Cancellation Request Status Advice002 | 305 | 12 | 6 | 0 |
| ✅ | `seev.041.002.14` **latest** | Corporate Action Instruction Cancellation Request Status Advice002 | 324 | 13 | 7 | 0 |
| ✅ | `seev.042.001.01` | Corporate Action Instruction Statement Report | 537 | 22 | 3 | 0 |
| ✅ | `seev.042.001.02` | Corporate Action Instruction Statement Report | 488 | 26 | 6 | 0 |
| ✅ | `seev.042.001.03` | Corporate Action Instruction Statement Report | 487 | 26 | 6 | 0 |
| ✅ | `seev.042.001.04` | Corporate Action Instruction Statement Report | 487 | 26 | 6 | 0 |
| ✅ | `seev.042.001.05` | Corporate Action Instruction Statement Report | 467 | 6 | 4 | 0 |
| ✅ | `seev.042.001.06` | Corporate Action Instruction Statement Report | 467 | 6 | 4 | 0 |
| ✅ | `seev.042.001.07` | Corporate Action Instruction Statement Report | 516 | 6 | 4 | 0 |
| ✅ | `seev.042.001.08` | Corporate Action Instruction Statement Report | 742 | 6 | 4 | 0 |
| ✅ | `seev.042.001.09` | Corporate Action Instruction Statement Report | 742 | 6 | 4 | 0 |
| ✅ | `seev.042.001.10` | Corporate Action Instruction Statement Report | 742 | 6 | 4 | 0 |
| ✅ | `seev.042.001.11` | Corporate Action Instruction Statement Report | 817 | 9 | 4 | 0 |
| ✅ | `seev.042.001.12` | Corporate Action Instruction Statement Report | 839 | 11 | 4 | 0 |
| ✅ | `seev.042.001.13` | Corporate Action Instruction Statement Report | 880 | 14 | 5 | 0 |
| ✅ | `seev.042.001.14` **latest** | Corporate Action Instruction Statement Report | 880 | 14 | 4 | 0 |
| ✅ | `seev.042.002.05` | Corporate Action Instruction Statement Report002 | 479 | 6 | 4 | 0 |
| ✅ | `seev.042.002.06` | Corporate Action Instruction Statement Report002 | 479 | 6 | 4 | 0 |
| ✅ | `seev.042.002.07` | Corporate Action Instruction Statement Report002 | 528 | 6 | 4 | 0 |
| ✅ | `seev.042.002.08` | Corporate Action Instruction Statement Report002 | 756 | 6 | 4 | 0 |
| ✅ | `seev.042.002.09` | Corporate Action Instruction Statement Report002 | 756 | 6 | 4 | 0 |
| ✅ | `seev.042.002.10` | Corporate Action Instruction Statement Report002 | 756 | 6 | 4 | 0 |
| ✅ | `seev.042.002.11` | Corporate Action Instruction Statement Report002 | 832 | 9 | 4 | 0 |
| ✅ | `seev.042.002.12` | Corporate Action Instruction Statement Report002 | 855 | 11 | 4 | 0 |
| ✅ | `seev.042.002.13` **latest** | Corporate Action Instruction Statement Report002 | 897 | 14 | 5 | 0 |
| ✅ | `seev.044.001.01` | Corporate Action Movement Preliminary Advice Cancellation Advice | 324 | 4 | 1 | 0 |
| ✅ | `seev.044.001.02` | Corporate Action Movement Preliminary Advice Cancellation Advice | 276 | 8 | 3 | 0 |
| ✅ | `seev.044.001.03` | Corporate Action Movement Preliminary Advice Cancellation Advice | 276 | 8 | 4 | 0 |
| ✅ | `seev.044.001.04` | Corporate Action Movement Preliminary Advice Cancellation Advice | 276 | 8 | 4 | 0 |
| ✅ | `seev.044.001.05` | Corporate Action Movement Preliminary Advice Cancellation Advice | 316 | 8 | 4 | 0 |
| ✅ | `seev.044.001.06` | Corporate Action Movement Preliminary Advice Cancellation Advice | 312 | 4 | 3 | 0 |
| ✅ | `seev.044.001.07` | Corporate Action Movement Preliminary Advice Cancellation Advice | 312 | 4 | 3 | 0 |
| ✅ | `seev.044.001.08` | Corporate Action Movement Preliminary Advice Cancellation Advice | 312 | 4 | 3 | 0 |
| ✅ | `seev.044.001.09` | Corporate Action Movement Preliminary Advice Cancellation Advice | 312 | 4 | 3 | 0 |
| ✅ | `seev.044.001.10` | Corporate Action Movement Preliminary Advice Cancellation Advice | 312 | 4 | 3 | 0 |
| ✅ | `seev.044.001.11` | Corporate Action Movement Preliminary Advice Cancellation Advice | 312 | 4 | 3 | 0 |
| ✅ | `seev.044.001.12` | Corporate Action Movement Preliminary Advice Cancellation Advice | 304 | 4 | 3 | 0 |
| ✅ | `seev.044.001.13` **latest** | Corporate Action Movement Preliminary Advice Cancellation Advice | 315 | 7 | 4 | 0 |
| ✅ | `seev.044.002.06` | Corporate Action Movement Preliminary Advice Cancellation Advice002 | 250 | 4 | 3 | 0 |
| ✅ | `seev.044.002.07` | Corporate Action Movement Preliminary Advice Cancellation Advice002 | 250 | 4 | 3 | 0 |
| ✅ | `seev.044.002.08` | Corporate Action Movement Preliminary Advice Cancellation Advice002 | 250 | 4 | 3 | 0 |
| ✅ | `seev.044.002.09` | Corporate Action Movement Preliminary Advice Cancellation Advice002 | 250 | 4 | 3 | 0 |
| ✅ | `seev.044.002.10` | Corporate Action Movement Preliminary Advice Cancellation Advice002 | 250 | 4 | 3 | 0 |
| ✅ | `seev.044.002.11` | Corporate Action Movement Preliminary Advice Cancellation Advice002 | 251 | 4 | 3 | 0 |
| ✅ | `seev.044.002.12` | Corporate Action Movement Preliminary Advice Cancellation Advice002 | 243 | 4 | 3 | 0 |
| ✅ | `seev.044.002.13` **latest** | Corporate Action Movement Preliminary Advice Cancellation Advice002 | 254 | 7 | 4 | 0 |
| ✅ | `seev.045.001.01` | Shareholders Identification Disclosure Request | 131 | 5 | 2 | 0 |
| ✅ | `seev.045.001.02` | Shareholders Identification Disclosure Request | 132 | 5 | 2 | 0 |
| ✅ | `seev.045.001.03` | Shareholders Identification Disclosure Request | 134 | 6 | 2 | 0 |
| ✅ | `seev.045.001.04` **latest** | Shareholders Identification Disclosure Request | 136 | 6 | 2 | 0 |
| ✅ | `seev.046.001.01` **latest** | Shareholders Identification Disclosure Request Cancellation Advice | 62 | 4 | 2 | 0 |
| ✅ | `seev.047.001.01` | Shareholders Identification Disclosure Response | 320 | 4 | 3 | 0 |
| ✅ | `seev.047.001.02` | Shareholders Identification Disclosure Response | 321 | 5 | 3 | 0 |
| ✅ | `seev.047.001.03` **latest** | Shareholders Identification Disclosure Response | 330 | 5 | 3 | 0 |
| ✅ | `seev.048.001.01` **latest** | Shareholder Identification Disclosure Response Cancellation Advice | 55 | 4 | 2 | 0 |
| ✅ | `seev.049.001.01` **latest** | Shareholder Identification Disclosure Response Status Advice | 73 | 4 | 2 | 0 |
| ✅ | `seev.050.001.01` | Market Claim Creation | 478 | 13 | 13 | 0 |
| ✅ | `seev.050.001.02` | Market Claim Creation | 483 | 13 | 13 | 0 |
| ✅ | `seev.050.001.03` | Market Claim Creation | 512 | 11 | 13 | 0 |
| ✅ | `seev.050.001.04` **latest** | Market Claim Creation | 513 | 11 | 13 | 0 |
| ✅ | `seev.051.001.01` | Market Claim Cancellation Request | 67 | 4 | 4 | 0 |
| ✅ | `seev.051.001.02` **latest** | Market Claim Cancellation Request | 73 | 4 | 4 | 0 |
| ✅ | `seev.052.001.01` | Market Claim Status Advice | 280 | 11 | 5 | 0 |
| ✅ | `seev.052.001.02` | Market Claim Status Advice | 281 | 11 | 5 | 0 |
| ✅ | `seev.052.001.03` | Market Claim Status Advice | 295 | 11 | 5 | 0 |
| ✅ | `seev.052.001.04` **latest** | Market Claim Status Advice | 299 | 12 | 5 | 0 |
| ✅ | `seev.053.001.01` | Market Claim Cancellation Request Status Advice | 207 | 10 | 4 | 0 |
| ✅ | `seev.053.001.02` | Market Claim Cancellation Request Status Advice | 208 | 10 | 4 | 0 |
| ✅ | `seev.053.001.03` | Market Claim Cancellation Request Status Advice | 221 | 11 | 5 | 0 |
| ✅ | `seev.053.001.04` **latest** | Market Claim Cancellation Request Status Advice | 222 | 11 | 4 | 0 |
| ✅ | `seev.060.001.01` **latest** | Buyer Protection Instruction | 190 | 5 | 5 | 0 |
| ✅ | `seev.061.001.01` **latest** | Buyer Protection Instruction Status Advice | 154 | 8 | 4 | 0 |
| ✅ | `seev.062.001.01` **latest** | Buyer Protection Instruction Cancellation Request | 102 | 5 | 4 | 0 |
| ✅ | `seev.063.001.01` **latest** | Buyer Protection Instruction Cancellation Request Status Advice | 155 | 8 | 4 | 0 |
| ✅ | `seev.064.001.01` **latest** | Buyer Protection Instruction Allegement Notification | 192 | 5 | 5 | 0 |
| ✅ | `seev.065.001.01` **latest** | Buyer Protection Instruction Allegement Removal Advice | 102 | 5 | 4 | 0 |
| ✅ | `seev.066.001.01` **latest** | Buyer Protection Instruction Report Request | 26 | 0 | 1 | 0 |
| ✅ | `seev.067.001.01` **latest** | Buyer Protection Instruction Report | 176 | 4 | 3 | 0 |

[All areas](../MessageCoverage.md)
