# seev: Securities Events

432 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `seev.001.001.02` | Meeting Notification | 481 | 2 | 3 | 36 |
| ✅ | `seev.001.001.03` | Meeting Notification | 513 | 2 | 6 | 39 |
| ✅ | `seev.001.001.04` | Meeting Notification | 522 | 2 | 6 | 39 |
| ✅ | `seev.001.001.05` | Meeting Notification | 661 | 6 | 9 | 43 |
| ✅ | `seev.001.001.06` | Meeting Notification | 725 | 10 | 7 | 44 |
| ✅ | `seev.001.001.07` | Meeting Notification | 726 | 10 | 7 | 44 |
| ✅ | `seev.001.001.08` | Meeting Notification | 756 | 9 | 7 | 44 |
| ✅ | `seev.001.001.09` | Meeting Notification | 783 | 9 | 8 | 46 |
| ✅ | `seev.001.001.10` | Meeting Notification | 809 | 13 | 8 | 49 |
| ✅ | `seev.001.001.11` | Meeting Notification | 809 | 13 | 8 | 49 |
| ✅ | `seev.001.001.12` | Meeting Notification | 827 | 14 | 8 | 51 |
| ✅ | `seev.001.001.13` **latest** | Meeting Notification | 832 | 14 | 10 | 52 |
| ✅ | `seev.002.001.02` | Meeting Cancellation | 130 | 0 | 5 | 2 |
| ✅ | `seev.002.001.03` | Meeting Cancellation | 140 | 0 | 5 | 3 |
| ✅ | `seev.002.001.04` | Meeting Cancellation | 144 | 0 | 5 | 3 |
| ✅ | `seev.002.001.05` | Meeting Cancellation | 120 | 4 | 5 | 5 |
| ✅ | `seev.002.001.06` | Meeting Cancellation | 218 | 5 | 4 | 9 |
| ✅ | `seev.002.001.07` | Meeting Cancellation | 233 | 5 | 4 | 9 |
| ✅ | `seev.002.001.08` | Meeting Cancellation | 235 | 5 | 4 | 9 |
| ✅ | `seev.002.001.09` | Meeting Cancellation | 243 | 8 | 4 | 10 |
| ✅ | `seev.002.001.10` **latest** | Meeting Cancellation | 248 | 8 | 4 | 10 |
| ✅ | `seev.003.001.02` | Meeting Entitlement Notification | 127 | 0 | 1 | 2 |
| ✅ | `seev.003.001.03` | Meeting Entitlement Notification | 133 | 0 | 1 | 3 |
| ✅ | `seev.003.001.04` | Meeting Entitlement Notification | 151 | 0 | 1 | 3 |
| ✅ | `seev.003.001.05` | Meeting Entitlement Notification | 131 | 4 | 4 | 5 |
| ✅ | `seev.003.001.06` | Meeting Entitlement Notification | 368 | 6 | 3 | 11 |
| ✅ | `seev.003.001.07` | Meeting Entitlement Notification | 397 | 6 | 3 | 11 |
| ✅ | `seev.003.001.08` | Meeting Entitlement Notification | 399 | 6 | 3 | 11 |
| ✅ | `seev.003.001.09` | Meeting Entitlement Notification | 407 | 9 | 3 | 12 |
| ✅ | `seev.003.001.10` **latest** | Meeting Entitlement Notification | 412 | 9 | 3 | 12 |
| ✅ | `seev.004.001.02` | Meeting Instruction | 325 | 3 | 2 | 9 |
| ✅ | `seev.004.001.03` | Meeting Instruction | 334 | 4 | 2 | 10 |
| ✅ | `seev.004.001.04` | Meeting Instruction | 338 | 4 | 2 | 10 |
| ✅ | `seev.004.001.05` | Meeting Instruction | 326 | 8 | 5 | 12 |
| ✅ | `seev.004.001.06` | Meeting Instruction | 706 | 10 | 4 | 44 |
| ✅ | `seev.004.001.07` | Meeting Instruction | 738 | 9 | 3 | 33 |
| ✅ | `seev.004.001.08` | Meeting Instruction | 740 | 9 | 3 | 33 |
| ✅ | `seev.004.001.09` | Meeting Instruction | 761 | 12 | 3 | 34 |
| ✅ | `seev.004.001.10` | Meeting Instruction | 767 | 13 | 3 | 34 |
| ✅ | `seev.004.001.11` **latest** | Meeting Instruction | 798 | 13 | 4 | 36 |
| ✅ | `seev.005.001.02` | Meeting Instruction Cancellation Request | 124 | 0 | 3 | 3 |
| ✅ | `seev.005.001.03` | Meeting Instruction Cancellation Request | 131 | 1 | 2 | 4 |
| ✅ | `seev.005.001.04` | Meeting Instruction Cancellation Request | 135 | 1 | 2 | 4 |
| ✅ | `seev.005.001.05` | Meeting Instruction Cancellation Request | 116 | 5 | 5 | 6 |
| ✅ | `seev.005.001.06` | Meeting Instruction Cancellation Request | 210 | 5 | 4 | 8 |
| ✅ | `seev.005.001.07` | Meeting Instruction Cancellation Request | 225 | 5 | 4 | 8 |
| ✅ | `seev.005.001.08` | Meeting Instruction Cancellation Request | 229 | 5 | 4 | 8 |
| ✅ | `seev.005.001.09` | Meeting Instruction Cancellation Request | 237 | 8 | 4 | 9 |
| ✅ | `seev.005.001.10` **latest** | Meeting Instruction Cancellation Request | 242 | 8 | 4 | 9 |
| ✅ | `seev.006.001.02` | Meeting Instruction Status | 96 | 3 | 0 | 7 |
| ✅ | `seev.006.001.03` | Meeting Instruction Status | 119 | 3 | 0 | 8 |
| ✅ | `seev.006.001.04` | Meeting Instruction Status | 123 | 3 | 0 | 8 |
| ✅ | `seev.006.001.05` | Meeting Instruction Status | 98 | 7 | 2 | 9 |
| ✅ | `seev.006.001.06` | Meeting Instruction Status | 370 | 6 | 2 | 26 |
| ✅ | `seev.006.001.07` | Meeting Instruction Status | 350 | 6 | 2 | 21 |
| ✅ | `seev.006.001.08` | Meeting Instruction Status | 352 | 6 | 2 | 21 |
| ✅ | `seev.006.001.09` | Meeting Instruction Status | 437 | 10 | 2 | 24 |
| ✅ | `seev.006.001.10` | Meeting Instruction Status | 447 | 14 | 2 | 24 |
| ✅ | `seev.006.001.11` | Meeting Instruction Status | 455 | 17 | 4 | 24 |
| ✅ | `seev.006.001.12` **latest** | Meeting Instruction Status | 455 | 17 | 2 | 24 |
| ✅ | `seev.007.001.02` | Meeting Vote Execution Confirmation | 119 | 1 | 1 | 1 |
| ✅ | `seev.007.001.03` | Meeting Vote Execution Confirmation | 125 | 1 | 1 | 2 |
| ✅ | `seev.007.001.04` | Meeting Vote Execution Confirmation | 129 | 1 | 1 | 2 |
| ✅ | `seev.007.001.05` | Meeting Vote Execution Confirmation | 109 | 5 | 3 | 3 |
| ✅ | `seev.007.001.06` | Meeting Vote Execution Confirmation | 336 | 5 | 3 | 7 |
| ✅ | `seev.007.001.07` | Meeting Vote Execution Confirmation | 358 | 5 | 3 | 7 |
| ✅ | `seev.007.001.08` | Meeting Vote Execution Confirmation | 360 | 5 | 3 | 7 |
| ✅ | `seev.007.001.09` | Meeting Vote Execution Confirmation | 371 | 5 | 3 | 7 |
| ✅ | `seev.007.001.10` | Meeting Vote Execution Confirmation | 371 | 5 | 3 | 7 |
| ✅ | `seev.007.001.11` | Meeting Vote Execution Confirmation | 372 | 6 | 3 | 7 |
| ✅ | `seev.007.001.12` **latest** | Meeting Vote Execution Confirmation | 372 | 6 | 3 | 7 |
| ✅ | `seev.008.001.02` | Meeting Result Dissemination | 143 | 0 | 1 | 2 |
| ✅ | `seev.008.001.03` | Meeting Result Dissemination | 149 | 0 | 1 | 3 |
| ✅ | `seev.008.001.04` | Meeting Result Dissemination | 153 | 0 | 1 | 3 |
| ✅ | `seev.008.001.05` | Meeting Result Dissemination | 140 | 4 | 4 | 6 |
| ✅ | `seev.008.001.06` | Meeting Result Dissemination | 299 | 6 | 3 | 10 |
| ✅ | `seev.008.001.07` | Meeting Result Dissemination | 315 | 6 | 3 | 10 |
| ✅ | `seev.008.001.08` | Meeting Result Dissemination | 335 | 9 | 3 | 11 |
| ✅ | `seev.008.001.09` | Meeting Result Dissemination | 335 | 9 | 3 | 11 |
| ✅ | `seev.008.001.10` **latest** | Meeting Result Dissemination | 341 | 10 | 3 | 11 |
| ✅ | `seev.009.001.01` | Agent CA Notification Advice | 2,579 | 2 | 1 | 179 |
| ✅ | `seev.009.001.02` | Agent CA Notification Advice | 3,419 | 71 | 28 | 343 |
| ✅ | `seev.009.001.03` **latest** | Agent CA Notification Advice | 3,292 | 68 | 29 | 342 |
| ✅ | `seev.010.001.01` **latest** | Agent CA Notification Cancellation Request | 2,488 | 1 | 1 | 174 |
| ✅ | `seev.011.001.01` | Agent CA Notification Status Advice | 162 | 2 | 0 | 7 |
| ✅ | `seev.011.001.02` | Agent CA Notification Status Advice | 144 | 4 | 2 | 10 |
| ✅ | `seev.011.001.03` | Agent CA Notification Status Advice | 151 | 4 | 2 | 10 |
| ✅ | `seev.011.001.04` **latest** | Agent CA Notification Status Advice | 173 | 4 | 2 | 12 |
| ✅ | `seev.012.001.01` **latest** | Agent CA Election Advice | 409 | 1 | 4 | 12 |
| ✅ | `seev.013.001.01` **latest** | Agent CA Election Amendment Request | 183 | 0 | 1 | 5 |
| ✅ | `seev.014.001.01` **latest** | Agent CA Election Cancellation Request | 232 | 0 | 1 | 8 |
| ✅ | `seev.015.001.01` **latest** | Agent CA Election Status Advice | 154 | 3 | 1 | 9 |
| ✅ | `seev.016.001.01` **latest** | Agent CA Distribution Breakdown Advice | 163 | 0 | 1 | 6 |
| ✅ | `seev.017.001.01` **latest** | Agent CA Global Distribution Authorisation Request | 227 | 1 | 1 | 11 |
| ✅ | `seev.018.001.01` **latest** | Agent CA Global Distribution Status Advice | 129 | 0 | 1 | 7 |
| ✅ | `seev.019.001.01` **latest** | Agent CA Movement Instruction | 367 | 0 | 3 | 13 |
| ✅ | `seev.020.001.01` **latest** | Agent CA Movement Cancellation Request | 368 | 0 | 1 | 13 |
| ✅ | `seev.021.001.01` **latest** | Agent CA Movement Confirmation | 210 | 0 | 1 | 9 |
| ✅ | `seev.022.001.01` **latest** | Agent CA Movement Status Advice | 191 | 2 | 1 | 8 |
| ✅ | `seev.023.001.01` **latest** | Agent CA Information Advice | 276 | 0 | 1 | 6 |
| ✅ | `seev.024.001.01` **latest** | Agent CA Information Status Advice | 167 | 0 | 0 | 5 |
| ✅ | `seev.025.001.01` **latest** | Agent CA Standing Instruction Request | 189 | 0 | 0 | 3 |
| ✅ | `seev.026.001.01` **latest** | Agent CA Standing Instruction Cancellation Request | 164 | 0 | 0 | 3 |
| ✅ | `seev.027.001.01` **latest** | Agent CA Standing Instruction Status Advice | 118 | 2 | 0 | 6 |
| ✅ | `seev.028.001.01` **latest** | Agent CA Deactivation Instruction | 95 | 0 | 1 | 4 |
| ✅ | `seev.029.001.01` **latest** | Agent CA Deactivation Cancellation Request | 98 | 0 | 1 | 4 |
| ✅ | `seev.030.001.01` **latest** | Agent CA Deactivation Status Advice | 140 | 2 | 1 | 8 |
| ✅ | `seev.031.001.01` | Corporate Action Notification | 3,622 | 42 | 39 | 329 |
| ✅ | `seev.031.001.02` | Corporate Action Notification | 3,652 | 68 | 42 | 342 |
| ✅ | `seev.031.001.03` | Corporate Action Notification | 3,800 | 71 | 47 | 368 |
| ✅ | `seev.031.001.04` | Corporate Action Notification | 3,909 | 74 | 48 | 376 |
| ✅ | `seev.031.001.05` | Corporate Action Notification | 4,081 | 77 | 48 | 393 |
| ✅ | `seev.031.001.06` | Corporate Action Notification | 4,045 | 58 | 34 | 389 |
| ✅ | `seev.031.001.07` | Corporate Action Notification | 4,041 | 58 | 34 | 390 |
| ✅ | `seev.031.001.08` | Corporate Action Notification | 4,065 | 65 | 33 | 395 |
| ✅ | `seev.031.001.09` | Corporate Action Notification | 4,142 | 65 | 33 | 395 |
| ✅ | `seev.031.001.10` | Corporate Action Notification | 4,144 | 65 | 33 | 395 |
| ✅ | `seev.031.001.11` | Corporate Action Notification | 4,220 | 66 | 33 | 401 |
| ✅ | `seev.031.001.12` | Corporate Action Notification | 4,482 | 89 | 33 | 413 |
| ✅ | `seev.031.001.13` | Corporate Action Notification | 4,435 | 95 | 33 | 420 |
| ✅ | `seev.031.001.14` | Corporate Action Notification | 4,393 | 95 | 33 | 420 |
| ✅ | `seev.031.001.15` | Corporate Action Notification | 4,519 | 102 | 34 | 427 |
| ✅ | `seev.031.001.16` **latest** | Corporate Action Notification | 4,376 | 95 | 34 | 426 |
| ✅ | `seev.031.002.06` | Corporate Action Notification002 | 4,032 | 58 | 34 | 389 |
| ✅ | `seev.031.002.07` | Corporate Action Notification002 | 4,028 | 58 | 34 | 390 |
| ✅ | `seev.031.002.08` | Corporate Action Notification002 | 4,052 | 65 | 33 | 395 |
| ✅ | `seev.031.002.09` | Corporate Action Notification002 | 4,105 | 65 | 33 | 395 |
| ✅ | `seev.031.002.10` | Corporate Action Notification002 | 4,108 | 65 | 33 | 395 |
| ✅ | `seev.031.002.11` | Corporate Action Notification002 | 4,185 | 66 | 33 | 401 |
| ✅ | `seev.031.002.12` | Corporate Action Notification002 | 4,450 | 89 | 33 | 413 |
| ✅ | `seev.031.002.13` | Corporate Action Notification002 | 4,403 | 95 | 33 | 420 |
| ✅ | `seev.031.002.14` | Corporate Action Notification002 | 4,356 | 95 | 33 | 420 |
| ✅ | `seev.031.002.15` **latest** | Corporate Action Notification002 | 4,482 | 102 | 34 | 427 |
| ✅ | `seev.032.001.01` | Corporate Action Event Processing Status Advice | 118 | 4 | 3 | 5 |
| ✅ | `seev.032.001.02` | Corporate Action Event Processing Status Advice | 68 | 4 | 4 | 5 |
| ✅ | `seev.032.001.03` | Corporate Action Event Processing Status Advice | 68 | 4 | 5 | 5 |
| ✅ | `seev.032.001.04` | Corporate Action Event Processing Status Advice | 68 | 4 | 5 | 5 |
| ✅ | `seev.032.001.05` | Corporate Action Event Processing Status Advice | 65 | 1 | 3 | 5 |
| ✅ | `seev.032.001.06` | Corporate Action Event Processing Status Advice | 65 | 1 | 3 | 5 |
| ✅ | `seev.032.001.07` | Corporate Action Event Processing Status Advice | 65 | 1 | 3 | 5 |
| ✅ | `seev.032.001.08` | Corporate Action Event Processing Status Advice | 65 | 1 | 3 | 5 |
| ✅ | `seev.032.001.09` **latest** | Corporate Action Event Processing Status Advice | 72 | 2 | 3 | 5 |
| ✅ | `seev.032.002.05` | Corporate Action Event Processing Status Advice002 | 76 | 1 | 3 | 5 |
| ✅ | `seev.032.002.06` | Corporate Action Event Processing Status Advice002 | 76 | 1 | 3 | 5 |
| ✅ | `seev.032.002.07` | Corporate Action Event Processing Status Advice002 | 76 | 1 | 3 | 5 |
| ✅ | `seev.032.002.08` | Corporate Action Event Processing Status Advice002 | 76 | 1 | 3 | 5 |
| ✅ | `seev.032.002.09` **latest** | Corporate Action Event Processing Status Advice002 | 83 | 2 | 3 | 5 |
| ✅ | `seev.033.001.01` | Corporate Action Instruction | 978 | 13 | 14 | 74 |
| ✅ | `seev.033.001.02` | Corporate Action Instruction | 930 | 21 | 16 | 75 |
| ✅ | `seev.033.001.03` | Corporate Action Instruction | 916 | 21 | 16 | 72 |
| ✅ | `seev.033.001.04` | Corporate Action Instruction | 916 | 21 | 16 | 72 |
| ✅ | `seev.033.001.05` | Corporate Action Instruction | 968 | 21 | 16 | 75 |
| ✅ | `seev.033.001.06` | Corporate Action Instruction | 898 | 11 | 14 | 73 |
| ✅ | `seev.033.001.07` | Corporate Action Instruction | 903 | 11 | 14 | 73 |
| ✅ | `seev.033.001.08` | Corporate Action Instruction | 903 | 11 | 14 | 73 |
| ✅ | `seev.033.001.09` | Corporate Action Instruction | 923 | 11 | 14 | 75 |
| ✅ | `seev.033.001.10` | Corporate Action Instruction | 930 | 10 | 14 | 76 |
| ✅ | `seev.033.001.11` | Corporate Action Instruction | 944 | 11 | 14 | 77 |
| ✅ | `seev.033.001.12` | Corporate Action Instruction | 1,041 | 14 | 14 | 77 |
| ✅ | `seev.033.001.13` | Corporate Action Instruction | 1,061 | 14 | 13 | 77 |
| ✅ | `seev.033.001.14` **latest** | Corporate Action Instruction | 1,066 | 14 | 13 | 77 |
| ✅ | `seev.033.002.06` | Corporate Action Instruction002 | 918 | 11 | 14 | 73 |
| ✅ | `seev.033.002.07` | Corporate Action Instruction002 | 923 | 11 | 14 | 73 |
| ✅ | `seev.033.002.08` | Corporate Action Instruction002 | 923 | 11 | 14 | 73 |
| ✅ | `seev.033.002.09` | Corporate Action Instruction002 | 944 | 11 | 14 | 75 |
| ✅ | `seev.033.002.10` | Corporate Action Instruction002 | 951 | 10 | 14 | 76 |
| ✅ | `seev.033.002.11` | Corporate Action Instruction002 | 965 | 11 | 14 | 77 |
| ✅ | `seev.033.002.12` | Corporate Action Instruction002 | 1,063 | 14 | 14 | 77 |
| ✅ | `seev.033.002.13` **latest** | Corporate Action Instruction002 | 1,087 | 14 | 13 | 77 |
| ✅ | `seev.034.001.01` | Corporate Action Instruction Status Advice | 296 | 8 | 7 | 18 |
| ✅ | `seev.034.001.02` | Corporate Action Instruction Status Advice | 247 | 12 | 8 | 19 |
| ✅ | `seev.034.001.03` | Corporate Action Instruction Status Advice | 247 | 12 | 9 | 19 |
| ✅ | `seev.034.001.04` | Corporate Action Instruction Status Advice | 247 | 12 | 9 | 19 |
| ✅ | `seev.034.001.05` | Corporate Action Instruction Status Advice | 247 | 12 | 9 | 19 |
| ✅ | `seev.034.001.06` | Corporate Action Instruction Status Advice | 247 | 12 | 9 | 19 |
| ✅ | `seev.034.001.07` | Corporate Action Instruction Status Advice | 226 | 6 | 6 | 19 |
| ✅ | `seev.034.001.08` | Corporate Action Instruction Status Advice | 226 | 6 | 6 | 19 |
| ✅ | `seev.034.001.09` | Corporate Action Instruction Status Advice | 229 | 8 | 6 | 19 |
| ✅ | `seev.034.001.10` | Corporate Action Instruction Status Advice | 246 | 8 | 6 | 21 |
| ✅ | `seev.034.001.11` | Corporate Action Instruction Status Advice | 246 | 8 | 6 | 21 |
| ✅ | `seev.034.001.12` | Corporate Action Instruction Status Advice | 248 | 9 | 6 | 21 |
| ✅ | `seev.034.001.13` | Corporate Action Instruction Status Advice | 280 | 12 | 6 | 22 |
| ✅ | `seev.034.001.14` | Corporate Action Instruction Status Advice | 289 | 14 | 6 | 22 |
| ✅ | `seev.034.001.15` | Corporate Action Instruction Status Advice | 388 | 16 | 6 | 26 |
| ✅ | `seev.034.001.16` **latest** | Corporate Action Instruction Status Advice | 443 | 22 | 6 | 26 |
| ✅ | `seev.034.002.07` | Corporate Action Instruction Status Advice002 | 247 | 6 | 6 | 19 |
| ✅ | `seev.034.002.08` | Corporate Action Instruction Status Advice002 | 247 | 6 | 6 | 19 |
| ✅ | `seev.034.002.09` | Corporate Action Instruction Status Advice002 | 250 | 8 | 6 | 19 |
| ✅ | `seev.034.002.10` | Corporate Action Instruction Status Advice002 | 267 | 8 | 6 | 21 |
| ✅ | `seev.034.002.11` | Corporate Action Instruction Status Advice002 | 267 | 8 | 6 | 21 |
| ✅ | `seev.034.002.12` | Corporate Action Instruction Status Advice002 | 269 | 9 | 6 | 21 |
| ✅ | `seev.034.002.13` | Corporate Action Instruction Status Advice002 | 302 | 12 | 6 | 22 |
| ✅ | `seev.034.002.14` | Corporate Action Instruction Status Advice002 | 311 | 14 | 6 | 22 |
| ✅ | `seev.034.002.15` **latest** | Corporate Action Instruction Status Advice002 | 417 | 18 | 6 | 26 |
| ✅ | `seev.035.001.01` | Corporate Action Movement Preliminary Advice | 2,509 | 23 | 19 | 219 |
| ✅ | `seev.035.001.02` | Corporate Action Movement Preliminary Advice | 2,531 | 46 | 21 | 231 |
| ✅ | `seev.035.001.03` | Corporate Action Movement Preliminary Advice | 2,609 | 48 | 24 | 246 |
| ✅ | `seev.035.001.04` | Corporate Action Movement Preliminary Advice | 2,702 | 49 | 24 | 254 |
| ✅ | `seev.035.001.05` | Corporate Action Movement Preliminary Advice | 2,860 | 51 | 24 | 266 |
| ✅ | `seev.035.001.06` | Corporate Action Movement Preliminary Advice | 2,875 | 51 | 24 | 267 |
| ✅ | `seev.035.001.07` | Corporate Action Movement Preliminary Advice | 2,844 | 36 | 21 | 264 |
| ✅ | `seev.035.001.08` | Corporate Action Movement Preliminary Advice | 2,840 | 36 | 21 | 265 |
| ✅ | `seev.035.001.09` | Corporate Action Movement Preliminary Advice | 2,875 | 43 | 21 | 272 |
| ✅ | `seev.035.001.10` | Corporate Action Movement Preliminary Advice | 2,951 | 43 | 21 | 272 |
| ✅ | `seev.035.001.11` | Corporate Action Movement Preliminary Advice | 2,951 | 43 | 21 | 272 |
| ✅ | `seev.035.001.12` | Corporate Action Movement Preliminary Advice | 2,944 | 44 | 21 | 271 |
| ✅ | `seev.035.001.13` | Corporate Action Movement Preliminary Advice | 3,125 | 49 | 21 | 271 |
| ✅ | `seev.035.001.14` | Corporate Action Movement Preliminary Advice | 3,128 | 52 | 22 | 279 |
| ✅ | `seev.035.001.15` | Corporate Action Movement Preliminary Advice | 3,095 | 52 | 22 | 279 |
| ✅ | `seev.035.001.16` | Corporate Action Movement Preliminary Advice | 3,163 | 57 | 25 | 280 |
| ✅ | `seev.035.001.17` **latest** | Corporate Action Movement Preliminary Advice | 3,018 | 55 | 26 | 259 |
| ✅ | `seev.035.002.07` | Corporate Action Movement Preliminary Advice002 | 2,823 | 36 | 21 | 264 |
| ✅ | `seev.035.002.08` | Corporate Action Movement Preliminary Advice002 | 2,819 | 36 | 21 | 265 |
| ✅ | `seev.035.002.09` | Corporate Action Movement Preliminary Advice002 | 2,854 | 43 | 21 | 272 |
| ✅ | `seev.035.002.10` | Corporate Action Movement Preliminary Advice002 | 2,906 | 43 | 21 | 272 |
| ✅ | `seev.035.002.11` | Corporate Action Movement Preliminary Advice002 | 2,906 | 43 | 21 | 272 |
| ✅ | `seev.035.002.12` | Corporate Action Movement Preliminary Advice002 | 2,899 | 44 | 21 | 271 |
| ✅ | `seev.035.002.13` | Corporate Action Movement Preliminary Advice002 | 3,081 | 49 | 21 | 271 |
| ✅ | `seev.035.002.14` | Corporate Action Movement Preliminary Advice002 | 3,084 | 52 | 22 | 279 |
| ✅ | `seev.035.002.15` | Corporate Action Movement Preliminary Advice002 | 3,051 | 52 | 22 | 279 |
| ✅ | `seev.035.002.16` **latest** | Corporate Action Movement Preliminary Advice002 | 3,117 | 57 | 25 | 280 |
| ✅ | `seev.036.001.01` | Corporate Action Movement Confirmation | 2,138 | 39 | 31 | 130 |
| ✅ | `seev.036.001.02` | Corporate Action Movement Confirmation | 2,169 | 57 | 32 | 139 |
| ✅ | `seev.036.001.03` | Corporate Action Movement Confirmation | 2,237 | 59 | 36 | 145 |
| ✅ | `seev.036.001.04` | Corporate Action Movement Confirmation | 2,318 | 59 | 36 | 151 |
| ✅ | `seev.036.001.05` | Corporate Action Movement Confirmation | 2,457 | 62 | 36 | 161 |
| ✅ | `seev.036.001.06` | Corporate Action Movement Confirmation | 2,464 | 62 | 36 | 162 |
| ✅ | `seev.036.001.07` | Corporate Action Movement Confirmation | 2,408 | 27 | 34 | 161 |
| ✅ | `seev.036.001.08` | Corporate Action Movement Confirmation | 2,405 | 27 | 34 | 163 |
| ✅ | `seev.036.001.09` | Corporate Action Movement Confirmation | 2,412 | 33 | 33 | 162 |
| ✅ | `seev.036.001.10` | Corporate Action Movement Confirmation | 2,424 | 33 | 33 | 162 |
| ✅ | `seev.036.001.11` | Corporate Action Movement Confirmation | 2,426 | 33 | 33 | 162 |
| ✅ | `seev.036.001.12` | Corporate Action Movement Confirmation | 2,419 | 33 | 33 | 162 |
| ✅ | `seev.036.001.13` | Corporate Action Movement Confirmation | 2,582 | 58 | 33 | 162 |
| ✅ | `seev.036.001.14` | Corporate Action Movement Confirmation | 2,505 | 59 | 33 | 161 |
| ✅ | `seev.036.001.15` | Corporate Action Movement Confirmation | 2,517 | 59 | 33 | 161 |
| ✅ | `seev.036.001.16` | Corporate Action Movement Confirmation | 2,593 | 60 | 33 | 161 |
| ✅ | `seev.036.001.17` **latest** | Corporate Action Movement Confirmation | 2,541 | 62 | 32 | 158 |
| ✅ | `seev.036.002.07` | Corporate Action Movement Confirmation002 | 2,355 | 27 | 34 | 161 |
| ✅ | `seev.036.002.08` | Corporate Action Movement Confirmation002 | 2,352 | 27 | 34 | 163 |
| ✅ | `seev.036.002.09` | Corporate Action Movement Confirmation002 | 2,359 | 33 | 33 | 162 |
| ✅ | `seev.036.002.10` | Corporate Action Movement Confirmation002 | 2,371 | 33 | 33 | 162 |
| ✅ | `seev.036.002.11` | Corporate Action Movement Confirmation002 | 2,373 | 33 | 33 | 162 |
| ✅ | `seev.036.002.12` | Corporate Action Movement Confirmation002 | 2,366 | 33 | 33 | 162 |
| ✅ | `seev.036.002.13` | Corporate Action Movement Confirmation002 | 2,536 | 58 | 33 | 162 |
| ✅ | `seev.036.002.14` | Corporate Action Movement Confirmation002 | 2,459 | 59 | 33 | 161 |
| ✅ | `seev.036.002.15` | Corporate Action Movement Confirmation002 | 2,472 | 59 | 33 | 161 |
| ✅ | `seev.036.002.16` **latest** | Corporate Action Movement Confirmation002 | 2,547 | 60 | 33 | 161 |
| ✅ | `seev.037.001.01` | Corporate Action Movement Reversal Advice | 352 | 7 | 9 | 13 |
| ✅ | `seev.037.001.02` | Corporate Action Movement Reversal Advice | 304 | 15 | 11 | 15 |
| ✅ | `seev.037.001.03` | Corporate Action Movement Reversal Advice | 311 | 15 | 12 | 16 |
| ✅ | `seev.037.001.04` | Corporate Action Movement Reversal Advice | 318 | 15 | 12 | 16 |
| ✅ | `seev.037.001.05` | Corporate Action Movement Reversal Advice | 355 | 15 | 12 | 19 |
| ✅ | `seev.037.001.06` | Corporate Action Movement Reversal Advice | 362 | 15 | 12 | 20 |
| ✅ | `seev.037.001.07` | Corporate Action Movement Reversal Advice | 351 | 9 | 10 | 22 |
| ✅ | `seev.037.001.08` | Corporate Action Movement Reversal Advice | 351 | 9 | 10 | 22 |
| ✅ | `seev.037.001.09` | Corporate Action Movement Reversal Advice | 351 | 9 | 7 | 20 |
| ✅ | `seev.037.001.10` | Corporate Action Movement Reversal Advice | 351 | 9 | 7 | 20 |
| ✅ | `seev.037.001.11` | Corporate Action Movement Reversal Advice | 353 | 9 | 7 | 20 |
| ✅ | `seev.037.001.12` | Corporate Action Movement Reversal Advice | 353 | 9 | 7 | 20 |
| ✅ | `seev.037.001.13` | Corporate Action Movement Reversal Advice | 367 | 13 | 7 | 20 |
| ✅ | `seev.037.001.14` | Corporate Action Movement Reversal Advice | 339 | 13 | 7 | 20 |
| ✅ | `seev.037.001.15` | Corporate Action Movement Reversal Advice | 355 | 13 | 7 | 20 |
| ✅ | `seev.037.001.16` | Corporate Action Movement Reversal Advice | 366 | 13 | 7 | 20 |
| ✅ | `seev.037.001.17` **latest** | Corporate Action Movement Reversal Advice | 367 | 13 | 7 | 20 |
| ✅ | `seev.037.002.07` | Corporate Action Movement Reversal Advice002 | 349 | 9 | 10 | 22 |
| ✅ | `seev.037.002.08` | Corporate Action Movement Reversal Advice002 | 349 | 9 | 10 | 22 |
| ✅ | `seev.037.002.09` | Corporate Action Movement Reversal Advice002 | 349 | 9 | 7 | 20 |
| ✅ | `seev.037.002.10` | Corporate Action Movement Reversal Advice002 | 349 | 9 | 7 | 20 |
| ✅ | `seev.037.002.11` | Corporate Action Movement Reversal Advice002 | 351 | 9 | 7 | 20 |
| ✅ | `seev.037.002.12` | Corporate Action Movement Reversal Advice002 | 351 | 9 | 7 | 20 |
| ✅ | `seev.037.002.13` | Corporate Action Movement Reversal Advice002 | 366 | 13 | 7 | 20 |
| ✅ | `seev.037.002.14` | Corporate Action Movement Reversal Advice002 | 338 | 13 | 7 | 20 |
| ✅ | `seev.037.002.15` | Corporate Action Movement Reversal Advice002 | 354 | 13 | 7 | 20 |
| ✅ | `seev.037.002.16` **latest** | Corporate Action Movement Reversal Advice002 | 365 | 13 | 7 | 20 |
| ✅ | `seev.038.001.01` | Corporate Action Narrative | 152 | 4 | 2 | 7 |
| ✅ | `seev.038.001.02` | Corporate Action Narrative | 103 | 8 | 4 | 8 |
| ✅ | `seev.038.001.03` | Corporate Action Narrative | 102 | 8 | 5 | 8 |
| ✅ | `seev.038.001.04` | Corporate Action Narrative | 99 | 5 | 3 | 8 |
| ✅ | `seev.038.001.05` | Corporate Action Narrative | 99 | 5 | 3 | 8 |
| ✅ | `seev.038.001.06` | Corporate Action Narrative | 99 | 5 | 3 | 8 |
| ✅ | `seev.038.001.07` | Corporate Action Narrative | 105 | 5 | 3 | 8 |
| ✅ | `seev.038.001.08` | Corporate Action Narrative | 101 | 4 | 3 | 8 |
| ✅ | `seev.038.001.09` **latest** | Corporate Action Narrative | 111 | 7 | 4 | 8 |
| ✅ | `seev.038.002.04` | Corporate Action Narrative002 | 108 | 5 | 3 | 8 |
| ✅ | `seev.038.002.05` | Corporate Action Narrative002 | 108 | 5 | 3 | 8 |
| ✅ | `seev.038.002.06` | Corporate Action Narrative002 | 108 | 5 | 3 | 8 |
| ✅ | `seev.038.002.07` | Corporate Action Narrative002 | 115 | 5 | 3 | 8 |
| ✅ | `seev.038.002.08` | Corporate Action Narrative002 | 111 | 4 | 3 | 8 |
| ✅ | `seev.038.002.09` **latest** | Corporate Action Narrative002 | 121 | 7 | 4 | 8 |
| ✅ | `seev.039.001.01` | Corporate Action Cancellation Advice | 308 | 3 | 1 | 8 |
| ✅ | `seev.039.001.02` | Corporate Action Cancellation Advice | 259 | 7 | 3 | 9 |
| ✅ | `seev.039.001.03` | Corporate Action Cancellation Advice | 259 | 7 | 4 | 9 |
| ✅ | `seev.039.001.04` | Corporate Action Cancellation Advice | 259 | 7 | 4 | 9 |
| ✅ | `seev.039.001.05` | Corporate Action Cancellation Advice | 300 | 7 | 4 | 13 |
| ✅ | `seev.039.001.06` | Corporate Action Cancellation Advice | 297 | 4 | 3 | 13 |
| ✅ | `seev.039.001.07` | Corporate Action Cancellation Advice | 297 | 4 | 3 | 13 |
| ✅ | `seev.039.001.08` | Corporate Action Cancellation Advice | 305 | 4 | 3 | 14 |
| ✅ | `seev.039.001.09` | Corporate Action Cancellation Advice | 305 | 4 | 3 | 14 |
| ✅ | `seev.039.001.10` | Corporate Action Cancellation Advice | 305 | 4 | 3 | 14 |
| ✅ | `seev.039.001.11` | Corporate Action Cancellation Advice | 305 | 4 | 3 | 14 |
| ✅ | `seev.039.001.12` | Corporate Action Cancellation Advice | 297 | 4 | 3 | 14 |
| ✅ | `seev.039.001.13` **latest** | Corporate Action Cancellation Advice | 308 | 7 | 4 | 14 |
| ✅ | `seev.039.002.06` | Corporate Action Cancellation Advice002 | 235 | 4 | 3 | 13 |
| ✅ | `seev.039.002.07` | Corporate Action Cancellation Advice002 | 235 | 4 | 3 | 13 |
| ✅ | `seev.039.002.08` | Corporate Action Cancellation Advice002 | 244 | 4 | 3 | 14 |
| ✅ | `seev.039.002.09` | Corporate Action Cancellation Advice002 | 244 | 4 | 3 | 14 |
| ✅ | `seev.039.002.10` | Corporate Action Cancellation Advice002 | 244 | 4 | 3 | 14 |
| ✅ | `seev.039.002.11` | Corporate Action Cancellation Advice002 | 245 | 4 | 3 | 14 |
| ✅ | `seev.039.002.12` | Corporate Action Cancellation Advice002 | 237 | 4 | 3 | 14 |
| ✅ | `seev.039.002.13` **latest** | Corporate Action Cancellation Advice002 | 248 | 7 | 4 | 14 |
| ✅ | `seev.040.001.01` | Corporate Action Instruction Cancellation Request | 166 | 5 | 8 | 8 |
| ✅ | `seev.040.001.02` | Corporate Action Instruction Cancellation Request | 116 | 8 | 9 | 9 |
| ✅ | `seev.040.001.03` | Corporate Action Instruction Cancellation Request | 116 | 8 | 10 | 9 |
| ✅ | `seev.040.001.04` | Corporate Action Instruction Cancellation Request | 116 | 8 | 10 | 9 |
| ✅ | `seev.040.001.05` | Corporate Action Instruction Cancellation Request | 116 | 8 | 10 | 9 |
| ✅ | `seev.040.001.06` | Corporate Action Instruction Cancellation Request | 95 | 4 | 9 | 8 |
| ✅ | `seev.040.001.07` | Corporate Action Instruction Cancellation Request | 95 | 4 | 9 | 8 |
| ✅ | `seev.040.001.08` | Corporate Action Instruction Cancellation Request | 98 | 4 | 9 | 9 |
| ✅ | `seev.040.001.09` | Corporate Action Instruction Cancellation Request | 98 | 4 | 9 | 9 |
| ✅ | `seev.040.001.10` | Corporate Action Instruction Cancellation Request | 99 | 5 | 9 | 9 |
| ✅ | `seev.040.001.11` | Corporate Action Instruction Cancellation Request | 104 | 8 | 9 | 9 |
| ✅ | `seev.040.001.12` | Corporate Action Instruction Cancellation Request | 106 | 8 | 9 | 9 |
| ✅ | `seev.040.001.13` **latest** | Corporate Action Instruction Cancellation Request | 112 | 8 | 9 | 9 |
| ✅ | `seev.040.002.06` | Corporate Action Instruction Cancellation Request002 | 104 | 4 | 9 | 8 |
| ✅ | `seev.040.002.07` | Corporate Action Instruction Cancellation Request002 | 104 | 4 | 9 | 8 |
| ✅ | `seev.040.002.08` | Corporate Action Instruction Cancellation Request002 | 107 | 4 | 9 | 9 |
| ✅ | `seev.040.002.09` | Corporate Action Instruction Cancellation Request002 | 107 | 4 | 9 | 9 |
| ✅ | `seev.040.002.10` | Corporate Action Instruction Cancellation Request002 | 108 | 5 | 9 | 9 |
| ✅ | `seev.040.002.11` | Corporate Action Instruction Cancellation Request002 | 113 | 8 | 9 | 9 |
| ✅ | `seev.040.002.12` | Corporate Action Instruction Cancellation Request002 | 117 | 8 | 9 | 9 |
| ✅ | `seev.040.002.13` **latest** | Corporate Action Instruction Cancellation Request002 | 123 | 8 | 9 | 9 |
| ✅ | `seev.041.001.01` | Corporate Action Instruction Cancellation Request Status Advice | 294 | 8 | 7 | 16 |
| ✅ | `seev.041.001.02` | Corporate Action Instruction Cancellation Request Status Advice | 245 | 12 | 8 | 17 |
| ✅ | `seev.041.001.03` | Corporate Action Instruction Cancellation Request Status Advice | 245 | 12 | 9 | 17 |
| ✅ | `seev.041.001.04` | Corporate Action Instruction Cancellation Request Status Advice | 245 | 12 | 9 | 17 |
| ✅ | `seev.041.001.05` | Corporate Action Instruction Cancellation Request Status Advice | 234 | 12 | 9 | 16 |
| ✅ | `seev.041.001.06` | Corporate Action Instruction Cancellation Request Status Advice | 213 | 6 | 6 | 16 |
| ✅ | `seev.041.001.07` | Corporate Action Instruction Cancellation Request Status Advice | 213 | 6 | 6 | 16 |
| ✅ | `seev.041.001.08` | Corporate Action Instruction Cancellation Request Status Advice | 216 | 8 | 6 | 16 |
| ✅ | `seev.041.001.09` | Corporate Action Instruction Cancellation Request Status Advice | 232 | 8 | 6 | 18 |
| ✅ | `seev.041.001.10` | Corporate Action Instruction Cancellation Request Status Advice | 232 | 8 | 6 | 18 |
| ✅ | `seev.041.001.11` | Corporate Action Instruction Cancellation Request Status Advice | 233 | 9 | 6 | 18 |
| ✅ | `seev.041.001.12` | Corporate Action Instruction Cancellation Request Status Advice | 265 | 12 | 6 | 19 |
| ✅ | `seev.041.001.13` | Corporate Action Instruction Cancellation Request Status Advice | 265 | 12 | 6 | 19 |
| ✅ | `seev.041.001.14` | Corporate Action Instruction Cancellation Request Status Advice | 284 | 13 | 7 | 19 |
| ✅ | `seev.041.001.15` **latest** | Corporate Action Instruction Cancellation Request Status Advice | 288 | 14 | 6 | 19 |
| ✅ | `seev.041.002.06` | Corporate Action Instruction Cancellation Request Status Advice002 | 233 | 6 | 6 | 16 |
| ✅ | `seev.041.002.07` | Corporate Action Instruction Cancellation Request Status Advice002 | 233 | 6 | 6 | 16 |
| ✅ | `seev.041.002.08` | Corporate Action Instruction Cancellation Request Status Advice002 | 236 | 8 | 6 | 16 |
| ✅ | `seev.041.002.09` | Corporate Action Instruction Cancellation Request Status Advice002 | 252 | 8 | 6 | 18 |
| ✅ | `seev.041.002.10` | Corporate Action Instruction Cancellation Request Status Advice002 | 252 | 8 | 6 | 18 |
| ✅ | `seev.041.002.11` | Corporate Action Instruction Cancellation Request Status Advice002 | 253 | 9 | 6 | 18 |
| ✅ | `seev.041.002.12` | Corporate Action Instruction Cancellation Request Status Advice002 | 286 | 12 | 6 | 19 |
| ✅ | `seev.041.002.13` | Corporate Action Instruction Cancellation Request Status Advice002 | 286 | 12 | 6 | 19 |
| ✅ | `seev.041.002.14` **latest** | Corporate Action Instruction Cancellation Request Status Advice002 | 305 | 13 | 7 | 19 |
| ✅ | `seev.042.001.01` | Corporate Action Instruction Statement Report | 500 | 22 | 3 | 37 |
| ✅ | `seev.042.001.02` | Corporate Action Instruction Statement Report | 450 | 26 | 6 | 38 |
| ✅ | `seev.042.001.03` | Corporate Action Instruction Statement Report | 449 | 26 | 6 | 38 |
| ✅ | `seev.042.001.04` | Corporate Action Instruction Statement Report | 449 | 26 | 6 | 38 |
| ✅ | `seev.042.001.05` | Corporate Action Instruction Statement Report | 429 | 6 | 4 | 38 |
| ✅ | `seev.042.001.06` | Corporate Action Instruction Statement Report | 429 | 6 | 4 | 38 |
| ✅ | `seev.042.001.07` | Corporate Action Instruction Statement Report | 475 | 6 | 4 | 41 |
| ✅ | `seev.042.001.08` | Corporate Action Instruction Statement Report | 675 | 6 | 4 | 67 |
| ✅ | `seev.042.001.09` | Corporate Action Instruction Statement Report | 675 | 6 | 4 | 67 |
| ✅ | `seev.042.001.10` | Corporate Action Instruction Statement Report | 675 | 6 | 4 | 67 |
| ✅ | `seev.042.001.11` | Corporate Action Instruction Statement Report | 750 | 9 | 4 | 67 |
| ✅ | `seev.042.001.12` | Corporate Action Instruction Statement Report | 771 | 11 | 4 | 68 |
| ✅ | `seev.042.001.13` | Corporate Action Instruction Statement Report | 809 | 14 | 5 | 71 |
| ✅ | `seev.042.001.14` **latest** | Corporate Action Instruction Statement Report | 809 | 14 | 4 | 71 |
| ✅ | `seev.042.002.05` | Corporate Action Instruction Statement Report002 | 441 | 6 | 4 | 38 |
| ✅ | `seev.042.002.06` | Corporate Action Instruction Statement Report002 | 441 | 6 | 4 | 38 |
| ✅ | `seev.042.002.07` | Corporate Action Instruction Statement Report002 | 487 | 6 | 4 | 41 |
| ✅ | `seev.042.002.08` | Corporate Action Instruction Statement Report002 | 689 | 6 | 4 | 67 |
| ✅ | `seev.042.002.09` | Corporate Action Instruction Statement Report002 | 689 | 6 | 4 | 67 |
| ✅ | `seev.042.002.10` | Corporate Action Instruction Statement Report002 | 689 | 6 | 4 | 67 |
| ✅ | `seev.042.002.11` | Corporate Action Instruction Statement Report002 | 765 | 9 | 4 | 67 |
| ✅ | `seev.042.002.12` | Corporate Action Instruction Statement Report002 | 787 | 11 | 4 | 68 |
| ✅ | `seev.042.002.13` **latest** | Corporate Action Instruction Statement Report002 | 826 | 14 | 5 | 71 |
| ✅ | `seev.044.001.01` | Corporate Action Movement Preliminary Advice Cancellation Advice | 316 | 4 | 1 | 8 |
| ✅ | `seev.044.001.02` | Corporate Action Movement Preliminary Advice Cancellation Advice | 267 | 8 | 3 | 9 |
| ✅ | `seev.044.001.03` | Corporate Action Movement Preliminary Advice Cancellation Advice | 267 | 8 | 4 | 9 |
| ✅ | `seev.044.001.04` | Corporate Action Movement Preliminary Advice Cancellation Advice | 267 | 8 | 4 | 9 |
| ✅ | `seev.044.001.05` | Corporate Action Movement Preliminary Advice Cancellation Advice | 305 | 8 | 4 | 11 |
| ✅ | `seev.044.001.06` | Corporate Action Movement Preliminary Advice Cancellation Advice | 301 | 4 | 3 | 11 |
| ✅ | `seev.044.001.07` | Corporate Action Movement Preliminary Advice Cancellation Advice | 301 | 4 | 3 | 11 |
| ✅ | `seev.044.001.08` | Corporate Action Movement Preliminary Advice Cancellation Advice | 301 | 4 | 3 | 11 |
| ✅ | `seev.044.001.09` | Corporate Action Movement Preliminary Advice Cancellation Advice | 301 | 4 | 3 | 11 |
| ✅ | `seev.044.001.10` | Corporate Action Movement Preliminary Advice Cancellation Advice | 301 | 4 | 3 | 11 |
| ✅ | `seev.044.001.11` | Corporate Action Movement Preliminary Advice Cancellation Advice | 301 | 4 | 3 | 11 |
| ✅ | `seev.044.001.12` | Corporate Action Movement Preliminary Advice Cancellation Advice | 293 | 4 | 3 | 11 |
| ✅ | `seev.044.001.13` **latest** | Corporate Action Movement Preliminary Advice Cancellation Advice | 304 | 7 | 4 | 11 |
| ✅ | `seev.044.002.06` | Corporate Action Movement Preliminary Advice Cancellation Advice002 | 239 | 4 | 3 | 11 |
| ✅ | `seev.044.002.07` | Corporate Action Movement Preliminary Advice Cancellation Advice002 | 239 | 4 | 3 | 11 |
| ✅ | `seev.044.002.08` | Corporate Action Movement Preliminary Advice Cancellation Advice002 | 239 | 4 | 3 | 11 |
| ✅ | `seev.044.002.09` | Corporate Action Movement Preliminary Advice Cancellation Advice002 | 239 | 4 | 3 | 11 |
| ✅ | `seev.044.002.10` | Corporate Action Movement Preliminary Advice Cancellation Advice002 | 239 | 4 | 3 | 11 |
| ✅ | `seev.044.002.11` | Corporate Action Movement Preliminary Advice Cancellation Advice002 | 240 | 4 | 3 | 11 |
| ✅ | `seev.044.002.12` | Corporate Action Movement Preliminary Advice Cancellation Advice002 | 232 | 4 | 3 | 11 |
| ✅ | `seev.044.002.13` **latest** | Corporate Action Movement Preliminary Advice Cancellation Advice002 | 243 | 7 | 4 | 11 |
| ✅ | `seev.045.001.01` | Shareholders Identification Disclosure Request | 125 | 5 | 2 | 6 |
| ✅ | `seev.045.001.02` | Shareholders Identification Disclosure Request | 126 | 5 | 2 | 6 |
| ✅ | `seev.045.001.03` | Shareholders Identification Disclosure Request | 128 | 6 | 2 | 6 |
| ✅ | `seev.045.001.04` **latest** | Shareholders Identification Disclosure Request | 130 | 6 | 2 | 6 |
| ✅ | `seev.046.001.01` **latest** | Shareholders Identification Disclosure Request Cancellation Advice | 60 | 4 | 2 | 2 |
| ✅ | `seev.047.001.01` | Shareholders Identification Disclosure Response | 308 | 4 | 3 | 12 |
| ✅ | `seev.047.001.02` | Shareholders Identification Disclosure Response | 309 | 5 | 3 | 12 |
| ✅ | `seev.047.001.03` **latest** | Shareholders Identification Disclosure Response | 318 | 5 | 3 | 12 |
| ✅ | `seev.048.001.01` **latest** | Shareholder Identification Disclosure Response Cancellation Advice | 53 | 4 | 2 | 2 |
| ✅ | `seev.049.001.01` **latest** | Shareholder Identification Disclosure Response Status Advice | 68 | 4 | 2 | 5 |
| ✅ | `seev.050.001.01` | Market Claim Creation | 458 | 13 | 13 | 20 |
| ✅ | `seev.050.001.02` | Market Claim Creation | 463 | 13 | 13 | 20 |
| ✅ | `seev.050.001.03` | Market Claim Creation | 492 | 11 | 13 | 20 |
| ✅ | `seev.050.001.04` **latest** | Market Claim Creation | 493 | 11 | 13 | 20 |
| ✅ | `seev.051.001.01` | Market Claim Cancellation Request | 63 | 4 | 4 | 4 |
| ✅ | `seev.051.001.02` **latest** | Market Claim Cancellation Request | 69 | 4 | 4 | 4 |
| ✅ | `seev.052.001.01` | Market Claim Status Advice | 259 | 11 | 5 | 21 |
| ✅ | `seev.052.001.02` | Market Claim Status Advice | 260 | 11 | 5 | 21 |
| ✅ | `seev.052.001.03` | Market Claim Status Advice | 274 | 11 | 5 | 21 |
| ✅ | `seev.052.001.04` **latest** | Market Claim Status Advice | 278 | 12 | 5 | 21 |
| ✅ | `seev.053.001.01` | Market Claim Cancellation Request Status Advice | 191 | 10 | 4 | 16 |
| ✅ | `seev.053.001.02` | Market Claim Cancellation Request Status Advice | 192 | 10 | 4 | 16 |
| ✅ | `seev.053.001.03` | Market Claim Cancellation Request Status Advice | 205 | 11 | 5 | 16 |
| ✅ | `seev.053.001.04` **latest** | Market Claim Cancellation Request Status Advice | 206 | 11 | 4 | 16 |
| ✅ | `seev.060.001.01` **latest** | Buyer Protection Instruction | 174 | 5 | 5 | 16 |
| ✅ | `seev.061.001.01` **latest** | Buyer Protection Instruction Status Advice | 139 | 8 | 4 | 15 |
| ✅ | `seev.062.001.01` **latest** | Buyer Protection Instruction Cancellation Request | 92 | 5 | 4 | 10 |
| ✅ | `seev.063.001.01` **latest** | Buyer Protection Instruction Cancellation Request Status Advice | 140 | 8 | 4 | 15 |
| ✅ | `seev.064.001.01` **latest** | Buyer Protection Instruction Allegement Notification | 176 | 5 | 5 | 16 |
| ✅ | `seev.065.001.01` **latest** | Buyer Protection Instruction Allegement Removal Advice | 91 | 5 | 4 | 11 |
| ✅ | `seev.066.001.01` **latest** | Buyer Protection Instruction Report Request | 26 | 0 | 1 | 0 |
| ✅ | `seev.067.001.01` **latest** | Buyer Protection Instruction Report | 166 | 4 | 3 | 10 |

[All areas](../MessageCoverage.md)
