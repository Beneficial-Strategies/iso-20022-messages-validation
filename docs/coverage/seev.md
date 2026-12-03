# seev: Securities Events

432 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Not enforced* are the rules of the specification that cannot be checked on the message, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Not enforced |
|:-:|---|---|--:|--:|--:|
| ✅ | `seev.001.001.02` | Meeting Notification | 481 | 2 | 37 |
| ✅ | `seev.001.001.03` | Meeting Notification | 513 | 2 | 40 |
| ✅ | `seev.001.001.04` | Meeting Notification | 522 | 2 | 40 |
| ✅ | `seev.001.001.05` | Meeting Notification | 661 | 6 | 46 |
| ✅ | `seev.001.001.06` | Meeting Notification | 725 | 10 | 45 |
| ✅ | `seev.001.001.07` | Meeting Notification | 726 | 10 | 45 |
| ✅ | `seev.001.001.08` | Meeting Notification | 756 | 9 | 45 |
| ✅ | `seev.001.001.09` | Meeting Notification | 783 | 9 | 48 |
| ✅ | `seev.001.001.10` | Meeting Notification | 809 | 13 | 51 |
| ✅ | `seev.001.001.11` | Meeting Notification | 809 | 13 | 51 |
| ✅ | `seev.001.001.12` | Meeting Notification | 827 | 14 | 53 |
| ✅ | `seev.001.001.13` **latest** | Meeting Notification | 832 | 14 | 56 |
| ✅ | `seev.002.001.02` | Meeting Cancellation | 130 | 0 | 2 |
| ✅ | `seev.002.001.03` | Meeting Cancellation | 140 | 0 | 3 |
| ✅ | `seev.002.001.04` | Meeting Cancellation | 144 | 0 | 3 |
| ✅ | `seev.002.001.05` | Meeting Cancellation | 120 | 4 | 7 |
| ✅ | `seev.002.001.06` | Meeting Cancellation | 218 | 5 | 10 |
| ✅ | `seev.002.001.07` | Meeting Cancellation | 233 | 5 | 10 |
| ✅ | `seev.002.001.08` | Meeting Cancellation | 235 | 5 | 10 |
| ✅ | `seev.002.001.09` | Meeting Cancellation | 243 | 8 | 11 |
| ✅ | `seev.002.001.10` **latest** | Meeting Cancellation | 248 | 8 | 11 |
| ✅ | `seev.003.001.02` | Meeting Entitlement Notification | 127 | 0 | 2 |
| ✅ | `seev.003.001.03` | Meeting Entitlement Notification | 133 | 0 | 3 |
| ✅ | `seev.003.001.04` | Meeting Entitlement Notification | 151 | 0 | 3 |
| ✅ | `seev.003.001.05` | Meeting Entitlement Notification | 131 | 4 | 7 |
| ✅ | `seev.003.001.06` | Meeting Entitlement Notification | 368 | 6 | 12 |
| ✅ | `seev.003.001.07` | Meeting Entitlement Notification | 397 | 6 | 12 |
| ✅ | `seev.003.001.08` | Meeting Entitlement Notification | 399 | 6 | 12 |
| ✅ | `seev.003.001.09` | Meeting Entitlement Notification | 407 | 9 | 13 |
| ✅ | `seev.003.001.10` **latest** | Meeting Entitlement Notification | 412 | 9 | 13 |
| ✅ | `seev.004.001.02` | Meeting Instruction | 325 | 3 | 10 |
| ✅ | `seev.004.001.03` | Meeting Instruction | 334 | 4 | 10 |
| ✅ | `seev.004.001.04` | Meeting Instruction | 338 | 4 | 10 |
| ✅ | `seev.004.001.05` | Meeting Instruction | 326 | 8 | 14 |
| ✅ | `seev.004.001.06` | Meeting Instruction | 706 | 10 | 45 |
| ✅ | `seev.004.001.07` | Meeting Instruction | 738 | 9 | 34 |
| ✅ | `seev.004.001.08` | Meeting Instruction | 740 | 9 | 34 |
| ✅ | `seev.004.001.09` | Meeting Instruction | 761 | 12 | 35 |
| ✅ | `seev.004.001.10` | Meeting Instruction | 767 | 13 | 35 |
| ✅ | `seev.004.001.11` **latest** | Meeting Instruction | 798 | 13 | 38 |
| ✅ | `seev.005.001.02` | Meeting Instruction Cancellation Request | 124 | 0 | 4 |
| ✅ | `seev.005.001.03` | Meeting Instruction Cancellation Request | 131 | 1 | 4 |
| ✅ | `seev.005.001.04` | Meeting Instruction Cancellation Request | 135 | 1 | 4 |
| ✅ | `seev.005.001.05` | Meeting Instruction Cancellation Request | 116 | 5 | 8 |
| ✅ | `seev.005.001.06` | Meeting Instruction Cancellation Request | 210 | 5 | 9 |
| ✅ | `seev.005.001.07` | Meeting Instruction Cancellation Request | 225 | 5 | 9 |
| ✅ | `seev.005.001.08` | Meeting Instruction Cancellation Request | 229 | 5 | 9 |
| ✅ | `seev.005.001.09` | Meeting Instruction Cancellation Request | 237 | 8 | 10 |
| ✅ | `seev.005.001.10` **latest** | Meeting Instruction Cancellation Request | 242 | 8 | 10 |
| ✅ | `seev.006.001.02` | Meeting Instruction Status | 96 | 3 | 7 |
| ✅ | `seev.006.001.03` | Meeting Instruction Status | 119 | 3 | 8 |
| ✅ | `seev.006.001.04` | Meeting Instruction Status | 123 | 3 | 8 |
| ✅ | `seev.006.001.05` | Meeting Instruction Status | 98 | 7 | 10 |
| ✅ | `seev.006.001.06` | Meeting Instruction Status | 370 | 6 | 27 |
| ✅ | `seev.006.001.07` | Meeting Instruction Status | 350 | 6 | 22 |
| ✅ | `seev.006.001.08` | Meeting Instruction Status | 352 | 6 | 22 |
| ✅ | `seev.006.001.09` | Meeting Instruction Status | 437 | 10 | 25 |
| ✅ | `seev.006.001.10` | Meeting Instruction Status | 447 | 14 | 25 |
| ✅ | `seev.006.001.11` | Meeting Instruction Status | 455 | 17 | 25 |
| ✅ | `seev.006.001.12` **latest** | Meeting Instruction Status | 455 | 17 | 25 |
| ✅ | `seev.007.001.02` | Meeting Vote Execution Confirmation | 119 | 1 | 1 |
| ✅ | `seev.007.001.03` | Meeting Vote Execution Confirmation | 125 | 1 | 2 |
| ✅ | `seev.007.001.04` | Meeting Vote Execution Confirmation | 129 | 1 | 2 |
| ✅ | `seev.007.001.05` | Meeting Vote Execution Confirmation | 109 | 5 | 4 |
| ✅ | `seev.007.001.06` | Meeting Vote Execution Confirmation | 336 | 5 | 8 |
| ✅ | `seev.007.001.07` | Meeting Vote Execution Confirmation | 358 | 5 | 8 |
| ✅ | `seev.007.001.08` | Meeting Vote Execution Confirmation | 360 | 5 | 8 |
| ✅ | `seev.007.001.09` | Meeting Vote Execution Confirmation | 371 | 5 | 8 |
| ✅ | `seev.007.001.10` | Meeting Vote Execution Confirmation | 371 | 5 | 8 |
| ✅ | `seev.007.001.11` | Meeting Vote Execution Confirmation | 372 | 6 | 8 |
| ✅ | `seev.007.001.12` **latest** | Meeting Vote Execution Confirmation | 372 | 6 | 8 |
| ✅ | `seev.008.001.02` | Meeting Result Dissemination | 143 | 0 | 2 |
| ✅ | `seev.008.001.03` | Meeting Result Dissemination | 149 | 0 | 3 |
| ✅ | `seev.008.001.04` | Meeting Result Dissemination | 153 | 0 | 3 |
| ✅ | `seev.008.001.05` | Meeting Result Dissemination | 140 | 4 | 8 |
| ✅ | `seev.008.001.06` | Meeting Result Dissemination | 299 | 6 | 11 |
| ✅ | `seev.008.001.07` | Meeting Result Dissemination | 315 | 6 | 11 |
| ✅ | `seev.008.001.08` | Meeting Result Dissemination | 335 | 9 | 12 |
| ✅ | `seev.008.001.09` | Meeting Result Dissemination | 335 | 9 | 12 |
| ✅ | `seev.008.001.10` **latest** | Meeting Result Dissemination | 341 | 10 | 12 |
| ✅ | `seev.009.001.01` | Agent CA Notification Advice | 2,579 | 2 | 180 |
| ✅ | `seev.009.001.02` | Agent CA Notification Advice | 3,419 | 71 | 362 |
| ✅ | `seev.009.001.03` **latest** | Agent CA Notification Advice | 3,292 | 68 | 362 |
| ✅ | `seev.010.001.01` **latest** | Agent CA Notification Cancellation Request | 2,488 | 1 | 175 |
| ✅ | `seev.011.001.01` | Agent CA Notification Status Advice | 162 | 2 | 7 |
| ✅ | `seev.011.001.02` | Agent CA Notification Status Advice | 144 | 4 | 11 |
| ✅ | `seev.011.001.03` | Agent CA Notification Status Advice | 151 | 4 | 11 |
| ✅ | `seev.011.001.04` **latest** | Agent CA Notification Status Advice | 173 | 4 | 13 |
| ✅ | `seev.012.001.01` **latest** | Agent CA Election Advice | 409 | 1 | 16 |
| ✅ | `seev.013.001.01` **latest** | Agent CA Election Amendment Request | 183 | 0 | 6 |
| ✅ | `seev.014.001.01` **latest** | Agent CA Election Cancellation Request | 232 | 0 | 9 |
| ✅ | `seev.015.001.01` **latest** | Agent CA Election Status Advice | 154 | 3 | 10 |
| ✅ | `seev.016.001.01` **latest** | Agent CA Distribution Breakdown Advice | 163 | 0 | 7 |
| ✅ | `seev.017.001.01` **latest** | Agent CA Global Distribution Authorisation Request | 227 | 1 | 12 |
| ✅ | `seev.018.001.01` **latest** | Agent CA Global Distribution Status Advice | 129 | 0 | 8 |
| ✅ | `seev.019.001.01` **latest** | Agent CA Movement Instruction | 367 | 0 | 16 |
| ✅ | `seev.020.001.01` **latest** | Agent CA Movement Cancellation Request | 368 | 0 | 14 |
| ✅ | `seev.021.001.01` **latest** | Agent CA Movement Confirmation | 210 | 0 | 10 |
| ✅ | `seev.022.001.01` **latest** | Agent CA Movement Status Advice | 191 | 2 | 9 |
| ✅ | `seev.023.001.01` **latest** | Agent CA Information Advice | 276 | 0 | 7 |
| ✅ | `seev.024.001.01` **latest** | Agent CA Information Status Advice | 167 | 0 | 5 |
| ✅ | `seev.025.001.01` **latest** | Agent CA Standing Instruction Request | 189 | 0 | 3 |
| ✅ | `seev.026.001.01` **latest** | Agent CA Standing Instruction Cancellation Request | 164 | 0 | 3 |
| ✅ | `seev.027.001.01` **latest** | Agent CA Standing Instruction Status Advice | 118 | 2 | 6 |
| ✅ | `seev.028.001.01` **latest** | Agent CA Deactivation Instruction | 95 | 0 | 5 |
| ✅ | `seev.029.001.01` **latest** | Agent CA Deactivation Cancellation Request | 98 | 0 | 5 |
| ✅ | `seev.030.001.01` **latest** | Agent CA Deactivation Status Advice | 140 | 2 | 9 |
| ✅ | `seev.031.001.01` | Corporate Action Notification | 3,622 | 42 | 363 |
| ✅ | `seev.031.001.02` | Corporate Action Notification | 3,652 | 68 | 374 |
| ✅ | `seev.031.001.03` | Corporate Action Notification | 3,800 | 71 | 404 |
| ✅ | `seev.031.001.04` | Corporate Action Notification | 3,909 | 74 | 413 |
| ✅ | `seev.031.001.05` | Corporate Action Notification | 4,081 | 77 | 430 |
| ✅ | `seev.031.001.06` | Corporate Action Notification | 4,045 | 58 | 413 |
| ✅ | `seev.031.001.07` | Corporate Action Notification | 4,041 | 58 | 414 |
| ✅ | `seev.031.001.08` | Corporate Action Notification | 4,065 | 65 | 418 |
| ✅ | `seev.031.001.09` | Corporate Action Notification | 4,142 | 65 | 418 |
| ✅ | `seev.031.001.10` | Corporate Action Notification | 4,144 | 65 | 418 |
| ✅ | `seev.031.001.11` | Corporate Action Notification | 4,220 | 66 | 424 |
| ✅ | `seev.031.001.12` | Corporate Action Notification | 4,482 | 89 | 436 |
| ✅ | `seev.031.001.13` | Corporate Action Notification | 4,435 | 95 | 443 |
| ✅ | `seev.031.001.14` | Corporate Action Notification | 4,393 | 95 | 443 |
| ✅ | `seev.031.001.15` | Corporate Action Notification | 4,519 | 102 | 451 |
| ✅ | `seev.031.001.16` **latest** | Corporate Action Notification | 4,376 | 95 | 450 |
| ✅ | `seev.031.002.06` | Corporate Action Notification002 | 4,032 | 58 | 413 |
| ✅ | `seev.031.002.07` | Corporate Action Notification002 | 4,028 | 58 | 414 |
| ✅ | `seev.031.002.08` | Corporate Action Notification002 | 4,052 | 65 | 418 |
| ✅ | `seev.031.002.09` | Corporate Action Notification002 | 4,105 | 65 | 418 |
| ✅ | `seev.031.002.10` | Corporate Action Notification002 | 4,108 | 65 | 418 |
| ✅ | `seev.031.002.11` | Corporate Action Notification002 | 4,185 | 66 | 424 |
| ✅ | `seev.031.002.12` | Corporate Action Notification002 | 4,450 | 89 | 436 |
| ✅ | `seev.031.002.13` | Corporate Action Notification002 | 4,403 | 95 | 443 |
| ✅ | `seev.031.002.14` | Corporate Action Notification002 | 4,356 | 95 | 443 |
| ✅ | `seev.031.002.15` **latest** | Corporate Action Notification002 | 4,482 | 102 | 451 |
| ✅ | `seev.032.001.01` | Corporate Action Event Processing Status Advice | 118 | 4 | 8 |
| ✅ | `seev.032.001.02` | Corporate Action Event Processing Status Advice | 68 | 4 | 9 |
| ✅ | `seev.032.001.03` | Corporate Action Event Processing Status Advice | 68 | 4 | 10 |
| ✅ | `seev.032.001.04` | Corporate Action Event Processing Status Advice | 68 | 4 | 10 |
| ✅ | `seev.032.001.05` | Corporate Action Event Processing Status Advice | 65 | 1 | 8 |
| ✅ | `seev.032.001.06` | Corporate Action Event Processing Status Advice | 65 | 1 | 8 |
| ✅ | `seev.032.001.07` | Corporate Action Event Processing Status Advice | 65 | 1 | 8 |
| ✅ | `seev.032.001.08` | Corporate Action Event Processing Status Advice | 65 | 1 | 8 |
| ✅ | `seev.032.001.09` **latest** | Corporate Action Event Processing Status Advice | 72 | 2 | 8 |
| ✅ | `seev.032.002.05` | Corporate Action Event Processing Status Advice002 | 76 | 1 | 8 |
| ✅ | `seev.032.002.06` | Corporate Action Event Processing Status Advice002 | 76 | 1 | 8 |
| ✅ | `seev.032.002.07` | Corporate Action Event Processing Status Advice002 | 76 | 1 | 8 |
| ✅ | `seev.032.002.08` | Corporate Action Event Processing Status Advice002 | 76 | 1 | 8 |
| ✅ | `seev.032.002.09` **latest** | Corporate Action Event Processing Status Advice002 | 83 | 2 | 8 |
| ✅ | `seev.033.001.01` | Corporate Action Instruction | 978 | 13 | 85 |
| ✅ | `seev.033.001.02` | Corporate Action Instruction | 930 | 21 | 86 |
| ✅ | `seev.033.001.03` | Corporate Action Instruction | 916 | 21 | 83 |
| ✅ | `seev.033.001.04` | Corporate Action Instruction | 916 | 21 | 83 |
| ✅ | `seev.033.001.05` | Corporate Action Instruction | 968 | 21 | 86 |
| ✅ | `seev.033.001.06` | Corporate Action Instruction | 898 | 11 | 83 |
| ✅ | `seev.033.001.07` | Corporate Action Instruction | 903 | 11 | 83 |
| ✅ | `seev.033.001.08` | Corporate Action Instruction | 903 | 11 | 83 |
| ✅ | `seev.033.001.09` | Corporate Action Instruction | 923 | 11 | 85 |
| ✅ | `seev.033.001.10` | Corporate Action Instruction | 930 | 10 | 86 |
| ✅ | `seev.033.001.11` | Corporate Action Instruction | 944 | 11 | 87 |
| ✅ | `seev.033.001.12` | Corporate Action Instruction | 1,041 | 14 | 87 |
| ✅ | `seev.033.001.13` | Corporate Action Instruction | 1,061 | 14 | 86 |
| ✅ | `seev.033.001.14` **latest** | Corporate Action Instruction | 1,066 | 14 | 86 |
| ✅ | `seev.033.002.06` | Corporate Action Instruction002 | 918 | 11 | 83 |
| ✅ | `seev.033.002.07` | Corporate Action Instruction002 | 923 | 11 | 83 |
| ✅ | `seev.033.002.08` | Corporate Action Instruction002 | 923 | 11 | 83 |
| ✅ | `seev.033.002.09` | Corporate Action Instruction002 | 944 | 11 | 85 |
| ✅ | `seev.033.002.10` | Corporate Action Instruction002 | 951 | 10 | 86 |
| ✅ | `seev.033.002.11` | Corporate Action Instruction002 | 965 | 11 | 87 |
| ✅ | `seev.033.002.12` | Corporate Action Instruction002 | 1,063 | 14 | 87 |
| ✅ | `seev.033.002.13` **latest** | Corporate Action Instruction002 | 1,087 | 14 | 86 |
| ✅ | `seev.034.001.01` | Corporate Action Instruction Status Advice | 296 | 8 | 25 |
| ✅ | `seev.034.001.02` | Corporate Action Instruction Status Advice | 247 | 12 | 26 |
| ✅ | `seev.034.001.03` | Corporate Action Instruction Status Advice | 247 | 12 | 27 |
| ✅ | `seev.034.001.04` | Corporate Action Instruction Status Advice | 247 | 12 | 27 |
| ✅ | `seev.034.001.05` | Corporate Action Instruction Status Advice | 247 | 12 | 27 |
| ✅ | `seev.034.001.06` | Corporate Action Instruction Status Advice | 247 | 12 | 27 |
| ✅ | `seev.034.001.07` | Corporate Action Instruction Status Advice | 226 | 6 | 24 |
| ✅ | `seev.034.001.08` | Corporate Action Instruction Status Advice | 226 | 6 | 24 |
| ✅ | `seev.034.001.09` | Corporate Action Instruction Status Advice | 229 | 8 | 24 |
| ✅ | `seev.034.001.10` | Corporate Action Instruction Status Advice | 246 | 8 | 26 |
| ✅ | `seev.034.001.11` | Corporate Action Instruction Status Advice | 246 | 8 | 26 |
| ✅ | `seev.034.001.12` | Corporate Action Instruction Status Advice | 248 | 9 | 26 |
| ✅ | `seev.034.001.13` | Corporate Action Instruction Status Advice | 280 | 12 | 27 |
| ✅ | `seev.034.001.14` | Corporate Action Instruction Status Advice | 289 | 14 | 27 |
| ✅ | `seev.034.001.15` | Corporate Action Instruction Status Advice | 388 | 16 | 31 |
| ✅ | `seev.034.001.16` **latest** | Corporate Action Instruction Status Advice | 443 | 22 | 31 |
| ✅ | `seev.034.002.07` | Corporate Action Instruction Status Advice002 | 247 | 6 | 24 |
| ✅ | `seev.034.002.08` | Corporate Action Instruction Status Advice002 | 247 | 6 | 24 |
| ✅ | `seev.034.002.09` | Corporate Action Instruction Status Advice002 | 250 | 8 | 24 |
| ✅ | `seev.034.002.10` | Corporate Action Instruction Status Advice002 | 267 | 8 | 26 |
| ✅ | `seev.034.002.11` | Corporate Action Instruction Status Advice002 | 267 | 8 | 26 |
| ✅ | `seev.034.002.12` | Corporate Action Instruction Status Advice002 | 269 | 9 | 26 |
| ✅ | `seev.034.002.13` | Corporate Action Instruction Status Advice002 | 302 | 12 | 27 |
| ✅ | `seev.034.002.14` | Corporate Action Instruction Status Advice002 | 311 | 14 | 27 |
| ✅ | `seev.034.002.15` **latest** | Corporate Action Instruction Status Advice002 | 417 | 18 | 31 |
| ✅ | `seev.035.001.01` | Corporate Action Movement Preliminary Advice | 2,509 | 23 | 236 |
| ✅ | `seev.035.001.02` | Corporate Action Movement Preliminary Advice | 2,531 | 46 | 246 |
| ✅ | `seev.035.001.03` | Corporate Action Movement Preliminary Advice | 2,609 | 48 | 264 |
| ✅ | `seev.035.001.04` | Corporate Action Movement Preliminary Advice | 2,702 | 49 | 272 |
| ✅ | `seev.035.001.05` | Corporate Action Movement Preliminary Advice | 2,860 | 51 | 284 |
| ✅ | `seev.035.001.06` | Corporate Action Movement Preliminary Advice | 2,875 | 51 | 285 |
| ✅ | `seev.035.001.07` | Corporate Action Movement Preliminary Advice | 2,844 | 36 | 279 |
| ✅ | `seev.035.001.08` | Corporate Action Movement Preliminary Advice | 2,840 | 36 | 280 |
| ✅ | `seev.035.001.09` | Corporate Action Movement Preliminary Advice | 2,875 | 43 | 287 |
| ✅ | `seev.035.001.10` | Corporate Action Movement Preliminary Advice | 2,951 | 43 | 287 |
| ✅ | `seev.035.001.11` | Corporate Action Movement Preliminary Advice | 2,951 | 43 | 287 |
| ✅ | `seev.035.001.12` | Corporate Action Movement Preliminary Advice | 2,944 | 44 | 286 |
| ✅ | `seev.035.001.13` | Corporate Action Movement Preliminary Advice | 3,125 | 49 | 286 |
| ✅ | `seev.035.001.14` | Corporate Action Movement Preliminary Advice | 3,128 | 52 | 295 |
| ✅ | `seev.035.001.15` | Corporate Action Movement Preliminary Advice | 3,095 | 52 | 295 |
| ✅ | `seev.035.001.16` | Corporate Action Movement Preliminary Advice | 3,163 | 57 | 299 |
| ✅ | `seev.035.001.17` **latest** | Corporate Action Movement Preliminary Advice | 3,018 | 55 | 279 |
| ✅ | `seev.035.002.07` | Corporate Action Movement Preliminary Advice002 | 2,823 | 36 | 279 |
| ✅ | `seev.035.002.08` | Corporate Action Movement Preliminary Advice002 | 2,819 | 36 | 280 |
| ✅ | `seev.035.002.09` | Corporate Action Movement Preliminary Advice002 | 2,854 | 43 | 287 |
| ✅ | `seev.035.002.10` | Corporate Action Movement Preliminary Advice002 | 2,906 | 43 | 287 |
| ✅ | `seev.035.002.11` | Corporate Action Movement Preliminary Advice002 | 2,906 | 43 | 287 |
| ✅ | `seev.035.002.12` | Corporate Action Movement Preliminary Advice002 | 2,899 | 44 | 286 |
| ✅ | `seev.035.002.13` | Corporate Action Movement Preliminary Advice002 | 3,081 | 49 | 286 |
| ✅ | `seev.035.002.14` | Corporate Action Movement Preliminary Advice002 | 3,084 | 52 | 295 |
| ✅ | `seev.035.002.15` | Corporate Action Movement Preliminary Advice002 | 3,051 | 52 | 295 |
| ✅ | `seev.035.002.16` **latest** | Corporate Action Movement Preliminary Advice002 | 3,117 | 57 | 299 |
| ✅ | `seev.036.001.01` | Corporate Action Movement Confirmation | 2,138 | 39 | 159 |
| ✅ | `seev.036.001.02` | Corporate Action Movement Confirmation | 2,169 | 57 | 166 |
| ✅ | `seev.036.001.03` | Corporate Action Movement Confirmation | 2,237 | 59 | 175 |
| ✅ | `seev.036.001.04` | Corporate Action Movement Confirmation | 2,318 | 59 | 181 |
| ✅ | `seev.036.001.05` | Corporate Action Movement Confirmation | 2,457 | 62 | 191 |
| ✅ | `seev.036.001.06` | Corporate Action Movement Confirmation | 2,464 | 62 | 192 |
| ✅ | `seev.036.001.07` | Corporate Action Movement Confirmation | 2,408 | 27 | 189 |
| ✅ | `seev.036.001.08` | Corporate Action Movement Confirmation | 2,405 | 27 | 191 |
| ✅ | `seev.036.001.09` | Corporate Action Movement Confirmation | 2,412 | 33 | 189 |
| ✅ | `seev.036.001.10` | Corporate Action Movement Confirmation | 2,424 | 33 | 189 |
| ✅ | `seev.036.001.11` | Corporate Action Movement Confirmation | 2,426 | 33 | 189 |
| ✅ | `seev.036.001.12` | Corporate Action Movement Confirmation | 2,419 | 33 | 189 |
| ✅ | `seev.036.001.13` | Corporate Action Movement Confirmation | 2,582 | 58 | 189 |
| ✅ | `seev.036.001.14` | Corporate Action Movement Confirmation | 2,505 | 59 | 188 |
| ✅ | `seev.036.001.15` | Corporate Action Movement Confirmation | 2,517 | 59 | 188 |
| ✅ | `seev.036.001.16` | Corporate Action Movement Confirmation | 2,593 | 60 | 188 |
| ✅ | `seev.036.001.17` **latest** | Corporate Action Movement Confirmation | 2,541 | 62 | 184 |
| ✅ | `seev.036.002.07` | Corporate Action Movement Confirmation002 | 2,355 | 27 | 189 |
| ✅ | `seev.036.002.08` | Corporate Action Movement Confirmation002 | 2,352 | 27 | 191 |
| ✅ | `seev.036.002.09` | Corporate Action Movement Confirmation002 | 2,359 | 33 | 189 |
| ✅ | `seev.036.002.10` | Corporate Action Movement Confirmation002 | 2,371 | 33 | 189 |
| ✅ | `seev.036.002.11` | Corporate Action Movement Confirmation002 | 2,373 | 33 | 189 |
| ✅ | `seev.036.002.12` | Corporate Action Movement Confirmation002 | 2,366 | 33 | 189 |
| ✅ | `seev.036.002.13` | Corporate Action Movement Confirmation002 | 2,536 | 58 | 189 |
| ✅ | `seev.036.002.14` | Corporate Action Movement Confirmation002 | 2,459 | 59 | 188 |
| ✅ | `seev.036.002.15` | Corporate Action Movement Confirmation002 | 2,472 | 59 | 188 |
| ✅ | `seev.036.002.16` **latest** | Corporate Action Movement Confirmation002 | 2,547 | 60 | 188 |
| ✅ | `seev.037.001.01` | Corporate Action Movement Reversal Advice | 352 | 7 | 21 |
| ✅ | `seev.037.001.02` | Corporate Action Movement Reversal Advice | 304 | 15 | 23 |
| ✅ | `seev.037.001.03` | Corporate Action Movement Reversal Advice | 311 | 15 | 25 |
| ✅ | `seev.037.001.04` | Corporate Action Movement Reversal Advice | 318 | 15 | 25 |
| ✅ | `seev.037.001.05` | Corporate Action Movement Reversal Advice | 355 | 15 | 28 |
| ✅ | `seev.037.001.06` | Corporate Action Movement Reversal Advice | 362 | 15 | 29 |
| ✅ | `seev.037.001.07` | Corporate Action Movement Reversal Advice | 351 | 9 | 29 |
| ✅ | `seev.037.001.08` | Corporate Action Movement Reversal Advice | 351 | 9 | 29 |
| ✅ | `seev.037.001.09` | Corporate Action Movement Reversal Advice | 351 | 9 | 24 |
| ✅ | `seev.037.001.10` | Corporate Action Movement Reversal Advice | 351 | 9 | 24 |
| ✅ | `seev.037.001.11` | Corporate Action Movement Reversal Advice | 353 | 9 | 24 |
| ✅ | `seev.037.001.12` | Corporate Action Movement Reversal Advice | 353 | 9 | 24 |
| ✅ | `seev.037.001.13` | Corporate Action Movement Reversal Advice | 367 | 13 | 24 |
| ✅ | `seev.037.001.14` | Corporate Action Movement Reversal Advice | 339 | 13 | 24 |
| ✅ | `seev.037.001.15` | Corporate Action Movement Reversal Advice | 355 | 13 | 24 |
| ✅ | `seev.037.001.16` | Corporate Action Movement Reversal Advice | 366 | 13 | 24 |
| ✅ | `seev.037.001.17` **latest** | Corporate Action Movement Reversal Advice | 367 | 13 | 24 |
| ✅ | `seev.037.002.07` | Corporate Action Movement Reversal Advice002 | 349 | 9 | 29 |
| ✅ | `seev.037.002.08` | Corporate Action Movement Reversal Advice002 | 349 | 9 | 29 |
| ✅ | `seev.037.002.09` | Corporate Action Movement Reversal Advice002 | 349 | 9 | 24 |
| ✅ | `seev.037.002.10` | Corporate Action Movement Reversal Advice002 | 349 | 9 | 24 |
| ✅ | `seev.037.002.11` | Corporate Action Movement Reversal Advice002 | 351 | 9 | 24 |
| ✅ | `seev.037.002.12` | Corporate Action Movement Reversal Advice002 | 351 | 9 | 24 |
| ✅ | `seev.037.002.13` | Corporate Action Movement Reversal Advice002 | 366 | 13 | 24 |
| ✅ | `seev.037.002.14` | Corporate Action Movement Reversal Advice002 | 338 | 13 | 24 |
| ✅ | `seev.037.002.15` | Corporate Action Movement Reversal Advice002 | 354 | 13 | 24 |
| ✅ | `seev.037.002.16` **latest** | Corporate Action Movement Reversal Advice002 | 365 | 13 | 24 |
| ✅ | `seev.038.001.01` | Corporate Action Narrative | 152 | 4 | 9 |
| ✅ | `seev.038.001.02` | Corporate Action Narrative | 103 | 8 | 11 |
| ✅ | `seev.038.001.03` | Corporate Action Narrative | 102 | 8 | 12 |
| ✅ | `seev.038.001.04` | Corporate Action Narrative | 99 | 5 | 10 |
| ✅ | `seev.038.001.05` | Corporate Action Narrative | 99 | 5 | 10 |
| ✅ | `seev.038.001.06` | Corporate Action Narrative | 99 | 5 | 10 |
| ✅ | `seev.038.001.07` | Corporate Action Narrative | 105 | 5 | 10 |
| ✅ | `seev.038.001.08` | Corporate Action Narrative | 101 | 4 | 10 |
| ✅ | `seev.038.001.09` **latest** | Corporate Action Narrative | 111 | 7 | 11 |
| ✅ | `seev.038.002.04` | Corporate Action Narrative002 | 108 | 5 | 10 |
| ✅ | `seev.038.002.05` | Corporate Action Narrative002 | 108 | 5 | 10 |
| ✅ | `seev.038.002.06` | Corporate Action Narrative002 | 108 | 5 | 10 |
| ✅ | `seev.038.002.07` | Corporate Action Narrative002 | 115 | 5 | 10 |
| ✅ | `seev.038.002.08` | Corporate Action Narrative002 | 111 | 4 | 10 |
| ✅ | `seev.038.002.09` **latest** | Corporate Action Narrative002 | 121 | 7 | 11 |
| ✅ | `seev.039.001.01` | Corporate Action Cancellation Advice | 308 | 3 | 9 |
| ✅ | `seev.039.001.02` | Corporate Action Cancellation Advice | 259 | 7 | 11 |
| ✅ | `seev.039.001.03` | Corporate Action Cancellation Advice | 259 | 7 | 12 |
| ✅ | `seev.039.001.04` | Corporate Action Cancellation Advice | 259 | 7 | 12 |
| ✅ | `seev.039.001.05` | Corporate Action Cancellation Advice | 300 | 7 | 16 |
| ✅ | `seev.039.001.06` | Corporate Action Cancellation Advice | 297 | 4 | 15 |
| ✅ | `seev.039.001.07` | Corporate Action Cancellation Advice | 297 | 4 | 15 |
| ✅ | `seev.039.001.08` | Corporate Action Cancellation Advice | 305 | 4 | 16 |
| ✅ | `seev.039.001.09` | Corporate Action Cancellation Advice | 305 | 4 | 16 |
| ✅ | `seev.039.001.10` | Corporate Action Cancellation Advice | 305 | 4 | 16 |
| ✅ | `seev.039.001.11` | Corporate Action Cancellation Advice | 305 | 4 | 16 |
| ✅ | `seev.039.001.12` | Corporate Action Cancellation Advice | 297 | 4 | 16 |
| ✅ | `seev.039.001.13` **latest** | Corporate Action Cancellation Advice | 308 | 7 | 17 |
| ✅ | `seev.039.002.06` | Corporate Action Cancellation Advice002 | 235 | 4 | 15 |
| ✅ | `seev.039.002.07` | Corporate Action Cancellation Advice002 | 235 | 4 | 15 |
| ✅ | `seev.039.002.08` | Corporate Action Cancellation Advice002 | 244 | 4 | 16 |
| ✅ | `seev.039.002.09` | Corporate Action Cancellation Advice002 | 244 | 4 | 16 |
| ✅ | `seev.039.002.10` | Corporate Action Cancellation Advice002 | 244 | 4 | 16 |
| ✅ | `seev.039.002.11` | Corporate Action Cancellation Advice002 | 245 | 4 | 16 |
| ✅ | `seev.039.002.12` | Corporate Action Cancellation Advice002 | 237 | 4 | 16 |
| ✅ | `seev.039.002.13` **latest** | Corporate Action Cancellation Advice002 | 248 | 7 | 17 |
| ✅ | `seev.040.001.01` | Corporate Action Instruction Cancellation Request | 166 | 5 | 15 |
| ✅ | `seev.040.001.02` | Corporate Action Instruction Cancellation Request | 116 | 8 | 16 |
| ✅ | `seev.040.001.03` | Corporate Action Instruction Cancellation Request | 116 | 8 | 17 |
| ✅ | `seev.040.001.04` | Corporate Action Instruction Cancellation Request | 116 | 8 | 17 |
| ✅ | `seev.040.001.05` | Corporate Action Instruction Cancellation Request | 116 | 8 | 17 |
| ✅ | `seev.040.001.06` | Corporate Action Instruction Cancellation Request | 95 | 4 | 15 |
| ✅ | `seev.040.001.07` | Corporate Action Instruction Cancellation Request | 95 | 4 | 15 |
| ✅ | `seev.040.001.08` | Corporate Action Instruction Cancellation Request | 98 | 4 | 16 |
| ✅ | `seev.040.001.09` | Corporate Action Instruction Cancellation Request | 98 | 4 | 16 |
| ✅ | `seev.040.001.10` | Corporate Action Instruction Cancellation Request | 99 | 5 | 16 |
| ✅ | `seev.040.001.11` | Corporate Action Instruction Cancellation Request | 104 | 8 | 16 |
| ✅ | `seev.040.001.12` | Corporate Action Instruction Cancellation Request | 106 | 8 | 16 |
| ✅ | `seev.040.001.13` **latest** | Corporate Action Instruction Cancellation Request | 112 | 8 | 16 |
| ✅ | `seev.040.002.06` | Corporate Action Instruction Cancellation Request002 | 104 | 4 | 15 |
| ✅ | `seev.040.002.07` | Corporate Action Instruction Cancellation Request002 | 104 | 4 | 15 |
| ✅ | `seev.040.002.08` | Corporate Action Instruction Cancellation Request002 | 107 | 4 | 16 |
| ✅ | `seev.040.002.09` | Corporate Action Instruction Cancellation Request002 | 107 | 4 | 16 |
| ✅ | `seev.040.002.10` | Corporate Action Instruction Cancellation Request002 | 108 | 5 | 16 |
| ✅ | `seev.040.002.11` | Corporate Action Instruction Cancellation Request002 | 113 | 8 | 16 |
| ✅ | `seev.040.002.12` | Corporate Action Instruction Cancellation Request002 | 117 | 8 | 16 |
| ✅ | `seev.040.002.13` **latest** | Corporate Action Instruction Cancellation Request002 | 123 | 8 | 16 |
| ✅ | `seev.041.001.01` | Corporate Action Instruction Cancellation Request Status Advice | 294 | 8 | 23 |
| ✅ | `seev.041.001.02` | Corporate Action Instruction Cancellation Request Status Advice | 245 | 12 | 24 |
| ✅ | `seev.041.001.03` | Corporate Action Instruction Cancellation Request Status Advice | 245 | 12 | 25 |
| ✅ | `seev.041.001.04` | Corporate Action Instruction Cancellation Request Status Advice | 245 | 12 | 25 |
| ✅ | `seev.041.001.05` | Corporate Action Instruction Cancellation Request Status Advice | 234 | 12 | 24 |
| ✅ | `seev.041.001.06` | Corporate Action Instruction Cancellation Request Status Advice | 213 | 6 | 21 |
| ✅ | `seev.041.001.07` | Corporate Action Instruction Cancellation Request Status Advice | 213 | 6 | 21 |
| ✅ | `seev.041.001.08` | Corporate Action Instruction Cancellation Request Status Advice | 216 | 8 | 21 |
| ✅ | `seev.041.001.09` | Corporate Action Instruction Cancellation Request Status Advice | 232 | 8 | 23 |
| ✅ | `seev.041.001.10` | Corporate Action Instruction Cancellation Request Status Advice | 232 | 8 | 23 |
| ✅ | `seev.041.001.11` | Corporate Action Instruction Cancellation Request Status Advice | 233 | 9 | 23 |
| ✅ | `seev.041.001.12` | Corporate Action Instruction Cancellation Request Status Advice | 265 | 12 | 24 |
| ✅ | `seev.041.001.13` | Corporate Action Instruction Cancellation Request Status Advice | 265 | 12 | 24 |
| ✅ | `seev.041.001.14` | Corporate Action Instruction Cancellation Request Status Advice | 284 | 13 | 24 |
| ✅ | `seev.041.001.15` **latest** | Corporate Action Instruction Cancellation Request Status Advice | 288 | 14 | 24 |
| ✅ | `seev.041.002.06` | Corporate Action Instruction Cancellation Request Status Advice002 | 233 | 6 | 21 |
| ✅ | `seev.041.002.07` | Corporate Action Instruction Cancellation Request Status Advice002 | 233 | 6 | 21 |
| ✅ | `seev.041.002.08` | Corporate Action Instruction Cancellation Request Status Advice002 | 236 | 8 | 21 |
| ✅ | `seev.041.002.09` | Corporate Action Instruction Cancellation Request Status Advice002 | 252 | 8 | 23 |
| ✅ | `seev.041.002.10` | Corporate Action Instruction Cancellation Request Status Advice002 | 252 | 8 | 23 |
| ✅ | `seev.041.002.11` | Corporate Action Instruction Cancellation Request Status Advice002 | 253 | 9 | 23 |
| ✅ | `seev.041.002.12` | Corporate Action Instruction Cancellation Request Status Advice002 | 286 | 12 | 24 |
| ✅ | `seev.041.002.13` | Corporate Action Instruction Cancellation Request Status Advice002 | 286 | 12 | 24 |
| ✅ | `seev.041.002.14` **latest** | Corporate Action Instruction Cancellation Request Status Advice002 | 305 | 13 | 24 |
| ✅ | `seev.042.001.01` | Corporate Action Instruction Statement Report | 500 | 22 | 40 |
| ✅ | `seev.042.001.02` | Corporate Action Instruction Statement Report | 450 | 26 | 43 |
| ✅ | `seev.042.001.03` | Corporate Action Instruction Statement Report | 449 | 26 | 43 |
| ✅ | `seev.042.001.04` | Corporate Action Instruction Statement Report | 449 | 26 | 43 |
| ✅ | `seev.042.001.05` | Corporate Action Instruction Statement Report | 429 | 6 | 41 |
| ✅ | `seev.042.001.06` | Corporate Action Instruction Statement Report | 429 | 6 | 41 |
| ✅ | `seev.042.001.07` | Corporate Action Instruction Statement Report | 475 | 6 | 44 |
| ✅ | `seev.042.001.08` | Corporate Action Instruction Statement Report | 675 | 6 | 70 |
| ✅ | `seev.042.001.09` | Corporate Action Instruction Statement Report | 675 | 6 | 70 |
| ✅ | `seev.042.001.10` | Corporate Action Instruction Statement Report | 675 | 6 | 70 |
| ✅ | `seev.042.001.11` | Corporate Action Instruction Statement Report | 750 | 9 | 70 |
| ✅ | `seev.042.001.12` | Corporate Action Instruction Statement Report | 771 | 11 | 71 |
| ✅ | `seev.042.001.13` | Corporate Action Instruction Statement Report | 809 | 14 | 74 |
| ✅ | `seev.042.001.14` **latest** | Corporate Action Instruction Statement Report | 809 | 14 | 74 |
| ✅ | `seev.042.002.05` | Corporate Action Instruction Statement Report002 | 441 | 6 | 41 |
| ✅ | `seev.042.002.06` | Corporate Action Instruction Statement Report002 | 441 | 6 | 41 |
| ✅ | `seev.042.002.07` | Corporate Action Instruction Statement Report002 | 487 | 6 | 44 |
| ✅ | `seev.042.002.08` | Corporate Action Instruction Statement Report002 | 689 | 6 | 70 |
| ✅ | `seev.042.002.09` | Corporate Action Instruction Statement Report002 | 689 | 6 | 70 |
| ✅ | `seev.042.002.10` | Corporate Action Instruction Statement Report002 | 689 | 6 | 70 |
| ✅ | `seev.042.002.11` | Corporate Action Instruction Statement Report002 | 765 | 9 | 70 |
| ✅ | `seev.042.002.12` | Corporate Action Instruction Statement Report002 | 787 | 11 | 71 |
| ✅ | `seev.042.002.13` **latest** | Corporate Action Instruction Statement Report002 | 826 | 14 | 74 |
| ✅ | `seev.044.001.01` | Corporate Action Movement Preliminary Advice Cancellation Advice | 316 | 4 | 9 |
| ✅ | `seev.044.001.02` | Corporate Action Movement Preliminary Advice Cancellation Advice | 267 | 8 | 11 |
| ✅ | `seev.044.001.03` | Corporate Action Movement Preliminary Advice Cancellation Advice | 267 | 8 | 12 |
| ✅ | `seev.044.001.04` | Corporate Action Movement Preliminary Advice Cancellation Advice | 267 | 8 | 12 |
| ✅ | `seev.044.001.05` | Corporate Action Movement Preliminary Advice Cancellation Advice | 305 | 8 | 14 |
| ✅ | `seev.044.001.06` | Corporate Action Movement Preliminary Advice Cancellation Advice | 301 | 4 | 13 |
| ✅ | `seev.044.001.07` | Corporate Action Movement Preliminary Advice Cancellation Advice | 301 | 4 | 13 |
| ✅ | `seev.044.001.08` | Corporate Action Movement Preliminary Advice Cancellation Advice | 301 | 4 | 13 |
| ✅ | `seev.044.001.09` | Corporate Action Movement Preliminary Advice Cancellation Advice | 301 | 4 | 13 |
| ✅ | `seev.044.001.10` | Corporate Action Movement Preliminary Advice Cancellation Advice | 301 | 4 | 13 |
| ✅ | `seev.044.001.11` | Corporate Action Movement Preliminary Advice Cancellation Advice | 301 | 4 | 13 |
| ✅ | `seev.044.001.12` | Corporate Action Movement Preliminary Advice Cancellation Advice | 293 | 4 | 13 |
| ✅ | `seev.044.001.13` **latest** | Corporate Action Movement Preliminary Advice Cancellation Advice | 304 | 7 | 14 |
| ✅ | `seev.044.002.06` | Corporate Action Movement Preliminary Advice Cancellation Advice002 | 239 | 4 | 13 |
| ✅ | `seev.044.002.07` | Corporate Action Movement Preliminary Advice Cancellation Advice002 | 239 | 4 | 13 |
| ✅ | `seev.044.002.08` | Corporate Action Movement Preliminary Advice Cancellation Advice002 | 239 | 4 | 13 |
| ✅ | `seev.044.002.09` | Corporate Action Movement Preliminary Advice Cancellation Advice002 | 239 | 4 | 13 |
| ✅ | `seev.044.002.10` | Corporate Action Movement Preliminary Advice Cancellation Advice002 | 239 | 4 | 13 |
| ✅ | `seev.044.002.11` | Corporate Action Movement Preliminary Advice Cancellation Advice002 | 240 | 4 | 13 |
| ✅ | `seev.044.002.12` | Corporate Action Movement Preliminary Advice Cancellation Advice002 | 232 | 4 | 13 |
| ✅ | `seev.044.002.13` **latest** | Corporate Action Movement Preliminary Advice Cancellation Advice002 | 243 | 7 | 14 |
| ✅ | `seev.045.001.01` | Shareholders Identification Disclosure Request | 125 | 5 | 7 |
| ✅ | `seev.045.001.02` | Shareholders Identification Disclosure Request | 126 | 5 | 7 |
| ✅ | `seev.045.001.03` | Shareholders Identification Disclosure Request | 128 | 6 | 7 |
| ✅ | `seev.045.001.04` **latest** | Shareholders Identification Disclosure Request | 130 | 6 | 7 |
| ✅ | `seev.046.001.01` **latest** | Shareholders Identification Disclosure Request Cancellation Advice | 60 | 4 | 3 |
| ✅ | `seev.047.001.01` | Shareholders Identification Disclosure Response | 308 | 4 | 14 |
| ✅ | `seev.047.001.02` | Shareholders Identification Disclosure Response | 309 | 5 | 14 |
| ✅ | `seev.047.001.03` **latest** | Shareholders Identification Disclosure Response | 318 | 5 | 14 |
| ✅ | `seev.048.001.01` **latest** | Shareholder Identification Disclosure Response Cancellation Advice | 53 | 4 | 3 |
| ✅ | `seev.049.001.01` **latest** | Shareholder Identification Disclosure Response Status Advice | 68 | 4 | 6 |
| ✅ | `seev.050.001.01` | Market Claim Creation | 458 | 13 | 30 |
| ✅ | `seev.050.001.02` | Market Claim Creation | 463 | 13 | 30 |
| ✅ | `seev.050.001.03` | Market Claim Creation | 492 | 11 | 30 |
| ✅ | `seev.050.001.04` **latest** | Market Claim Creation | 493 | 11 | 30 |
| ✅ | `seev.051.001.01` | Market Claim Cancellation Request | 63 | 4 | 6 |
| ✅ | `seev.051.001.02` **latest** | Market Claim Cancellation Request | 69 | 4 | 6 |
| ✅ | `seev.052.001.01` | Market Claim Status Advice | 259 | 11 | 23 |
| ✅ | `seev.052.001.02` | Market Claim Status Advice | 260 | 11 | 23 |
| ✅ | `seev.052.001.03` | Market Claim Status Advice | 274 | 11 | 23 |
| ✅ | `seev.052.001.04` **latest** | Market Claim Status Advice | 278 | 12 | 23 |
| ✅ | `seev.053.001.01` | Market Claim Cancellation Request Status Advice | 191 | 10 | 17 |
| ✅ | `seev.053.001.02` | Market Claim Cancellation Request Status Advice | 192 | 10 | 17 |
| ✅ | `seev.053.001.03` | Market Claim Cancellation Request Status Advice | 205 | 11 | 17 |
| ✅ | `seev.053.001.04` **latest** | Market Claim Cancellation Request Status Advice | 206 | 11 | 17 |
| ✅ | `seev.060.001.01` **latest** | Buyer Protection Instruction | 174 | 5 | 19 |
| ✅ | `seev.061.001.01` **latest** | Buyer Protection Instruction Status Advice | 139 | 8 | 17 |
| ✅ | `seev.062.001.01` **latest** | Buyer Protection Instruction Cancellation Request | 92 | 5 | 12 |
| ✅ | `seev.063.001.01` **latest** | Buyer Protection Instruction Cancellation Request Status Advice | 140 | 8 | 17 |
| ✅ | `seev.064.001.01` **latest** | Buyer Protection Instruction Allegement Notification | 176 | 5 | 19 |
| ✅ | `seev.065.001.01` **latest** | Buyer Protection Instruction Allegement Removal Advice | 91 | 5 | 13 |
| ✅ | `seev.066.001.01` **latest** | Buyer Protection Instruction Report Request | 26 | 0 | 1 |
| ✅ | `seev.067.001.01` **latest** | Buyer Protection Instruction Report | 166 | 4 | 13 |

[All areas](../MessageCoverage.md)
