-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Mar 18, 2026 at 09:03 AM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.3.0

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `realtimevotingsystemdb`
--

-- --------------------------------------------------------

--
-- Table structure for table `adminauditlogs`
--

CREATE TABLE `adminauditlogs` (
  `Id` int(11) NOT NULL,
  `AdminUsername` varchar(100) NOT NULL,
  `Action` varchar(50) NOT NULL,
  `Details` varchar(500) DEFAULT NULL,
  `Timestamp` datetime(6) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `adminauditlogs`
--

INSERT INTO `adminauditlogs` (`Id`, `AdminUsername`, `Action`, `Details`, `Timestamp`) VALUES
(1, 'admin@voting.local', 'Login', NULL, '2026-03-13 22:37:28.117816'),
(2, 'admin@voting.local', 'AddCandidate', 'Added candidate: log', '2026-03-13 22:37:36.670946'),
(3, 'admin@voting.local', 'ResetVotes', 'All votes reset to zero.', '2026-03-13 22:37:54.204357'),
(4, 'admin@voting.local', 'Login', NULL, '2026-03-13 22:46:42.699856'),
(5, 'admin@voting.local', 'RemoveCandidate', 'Removed candidate: log', '2026-03-13 22:47:16.812856'),
(6, 'admin@voting.local', 'RenameCandidate', 'Renamed candidate: yeabsira endale → yeabsira endalew', '2026-03-13 22:53:34.224403'),
(7, 'admin@voting.local', 'AddCandidate', 'Added candidate: new', '2026-03-13 22:56:29.435652'),
(8, 'admin@voting.local', 'Login', NULL, '2026-03-13 22:57:23.466685'),
(9, 'admin@voting.local', 'Login', NULL, '2026-03-13 23:42:18.414072'),
(10, 'admin@voting.local', 'Login', NULL, '2026-03-14 09:14:03.888901');

-- --------------------------------------------------------

--
-- Table structure for table `adminusers`
--

CREATE TABLE `adminusers` (
  `Id` int(11) NOT NULL,
  `Username` varchar(100) NOT NULL,
  `PasswordHash` longtext NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `adminusers`
--

INSERT INTO `adminusers` (`Id`, `Username`, `PasswordHash`) VALUES
(1, 'admin@voting.local', '12A8E54DAC27D9313E3CEABF11B7788D5C1C5C830078001A42B6F084B9E4E171');

-- --------------------------------------------------------

--
-- Table structure for table `candidates`
--

CREATE TABLE `candidates` (
  `Id` int(11) NOT NULL,
  `Name` varchar(100) NOT NULL,
  `VoteCount` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `candidates`
--

INSERT INTO `candidates` (`Id`, `Name`, `VoteCount`) VALUES
(1, 'yeabsira endalew', 12),
(2, 'Filmon Tekle', 8),
(3, 'Mekonnen Kebede', 5),
(4, 'mo', 0),
(5, 'yoni', 0),
(7, 'new', 0);

-- --------------------------------------------------------

--
-- Table structure for table `voters`
--

CREATE TABLE `voters` (
  `Id` int(11) NOT NULL,
  `FullName` varchar(200) NOT NULL,
  `Email` varchar(200) DEFAULT NULL,
  `StudentId` varchar(50) DEFAULT NULL,
  `RegisteredAt` datetime(6) NOT NULL,
  `PasswordHash` varchar(500) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `voters`
--

INSERT INTO `voters` (`Id`, `FullName`, `Email`, `StudentId`, `RegisteredAt`, `PasswordHash`) VALUES
(1, 'yoni', 'comradencm@gmail.com', 'ddu1402699', '2026-03-09 15:11:15.080839', NULL),
(2, 'mo', 'yoni@gmail.com', 'ddu1402345', '2026-03-09 15:13:23.084489', NULL),
(3, 'me', 'me@gmail.com', 'ddu762762', '2026-03-09 15:30:40.267118', 'A6xnQhbz4Vx2HuGl4lXwZ5U2I8iziLRFnhP5eNfIRvQ='),
(4, 'g', 'gm@gmail.com', 'ddu83749', '2026-03-13 22:05:38.869680', 'A6xnQhbz4Vx2HuGl4lXwZ5U2I8iziLRFnhP5eNfIRvQ='),
(5, 'Nahom Haileselassie', 'comrade@gmail.com', 'ddu777uuu', '2026-03-13 22:44:10.705036', 'A6xnQhbz4Vx2HuGl4lXwZ5U2I8iziLRFnhP5eNfIRvQ='),
(6, 'Hanna Tadesse', 'hanna.t@university.edu', 'STU1006', '2026-03-11 10:00:00.000000', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY='),
(7, 'Ephrem Hailu', 'ephrem.h@university.edu', 'STU1007', '2026-03-11 12:00:00.000000', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY='),
(8, 'Tigist Bekele', 'tigist.b@university.edu', 'STU1008', '2026-03-11 13:00:00.000000', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY='),
(9, 'Solomon Desta', 'solomon.d@university.edu', 'STU1009', '2026-03-12 08:00:00.000000', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY='),
(10, 'Rahel Assefa', 'rahel.a@university.edu', 'STU1010', '2026-03-12 09:00:00.000000', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY='),
(11, 'Biruk Alemu', 'biruk.a@university.edu', 'STU1011', '2026-03-12 11:00:00.000000', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY='),
(12, 'Marta Worku', 'marta.w@university.edu', 'STU1012', '2026-03-12 12:00:00.000000', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY='),
(13, 'Kaleb Negash', 'kaleb.n@university.edu', 'STU1013', '2026-03-13 08:00:00.000000', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY='),
(14, 'Selamawit Girma', 'selam.g@university.edu', 'STU1014', '2026-03-13 10:00:00.000000', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY='),
(15, 'Daniel Yohannes', 'daniel.y@university.edu', 'STU1015', '2026-03-13 13:00:00.000000', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY='),
(16, 'Frehiwot Mulugeta', 'frehiwot.m@university.edu', 'STU1016', '2026-03-14 08:00:00.000000', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY='),
(17, 'Samuel Tsegaye', 'samuel.t@university.edu', 'STU1017', '2026-03-14 09:00:00.000000', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY='),
(18, 'Bethlehem Fikadu', 'bethlehem.f@university.edu', 'STU1018', '2026-03-14 11:00:00.000000', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY='),
(19, 'Nathaniel Addis', 'nathaniel.a@university.edu', 'STU1019', '2026-03-14 14:00:00.000000', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY='),
(20, 'Lydia Hassen', 'lydia.h@university.edu', 'STU1020', '2026-03-15 08:00:00.000000', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY='),
(21, 'Michael Teshome', 'michael.t@university.edu', 'STU1021', '2026-03-15 10:00:00.000000', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY='),
(22, 'Ruth Demissie', 'ruth.d@university.edu', 'STU1022', '2026-03-15 12:00:00.000000', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY='),
(23, 'Joseph Kebede', 'joseph.k@university.edu', 'STU1023', '2026-03-15 13:00:00.000000', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY='),
(24, 'Grace Alemu', 'grace.a@university.edu', 'STU1024', '2026-03-16 08:00:00.000000', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY='),
(25, 'David Haile', 'david.h@university.edu', 'STU1025', '2026-03-16 09:00:00.000000', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY=');

-- --------------------------------------------------------

--
-- Table structure for table `votes`
--

CREATE TABLE `votes` (
  `Id` int(11) NOT NULL,
  `CandidateId` int(11) NOT NULL,
  `Timestamp` datetime(6) NOT NULL,
  `VoterId` int(11) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `votes`
--

INSERT INTO `votes` (`Id`, `CandidateId`, `Timestamp`, `VoterId`) VALUES
(1, 1, '2026-03-13 09:00:00.000000', 1),
(2, 1, '2026-03-13 09:02:00.000000', 2),
(3, 2, '2026-03-13 09:05:00.000000', 3),
(4, 1, '2026-03-13 09:08:00.000000', 4),
(5, 3, '2026-03-13 09:12:00.000000', 5),
(6, 1, '2026-03-13 09:15:00.000000', 6),
(7, 2, '2026-03-13 09:18:00.000000', 7),
(8, 1, '2026-03-13 09:22:00.000000', 8),
(9, 3, '2026-03-13 09:25:00.000000', 9),
(10, 1, '2026-03-13 09:28:00.000000', 10),
(11, 2, '2026-03-13 09:32:00.000000', 11),
(12, 1, '2026-03-13 09:35:00.000000', 12),
(13, 3, '2026-03-13 09:40:00.000000', 13),
(14, 2, '2026-03-13 09:45:00.000000', 14),
(15, 1, '2026-03-13 09:50:00.000000', 15),
(16, 2, '2026-03-13 09:55:00.000000', 16),
(17, 1, '2026-03-13 09:58:00.000000', 17),
(18, 3, '2026-03-13 10:00:00.000000', 18),
(19, 2, '2026-03-13 10:05:00.000000', 19),
(20, 1, '2026-03-13 10:10:00.000000', 20),
(21, 2, '2026-03-13 10:15:00.000000', 21),
(22, 3, '2026-03-13 10:18:00.000000', 22),
(23, 1, '2026-03-13 10:22:00.000000', 23),
(24, 2, '2026-03-13 10:25:00.000000', 24),
(25, 1, '2026-03-13 10:30:00.000000', 25),
(46, 1, '2026-03-13 22:56:44.245357', 3);

-- --------------------------------------------------------

--
-- Table structure for table `__efmigrationshistory`
--

CREATE TABLE `__efmigrationshistory` (
  `MigrationId` varchar(150) NOT NULL,
  `ProductVersion` varchar(32) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `__efmigrationshistory`
--

INSERT INTO `__efmigrationshistory` (`MigrationId`, `ProductVersion`) VALUES
('20260309142716_InitialCreate', '8.0.0'),
('20260309142945_SeedCandidates', '8.0.0'),
('20260309150904_AddVoterTable', '8.0.0'),
('20260309152357_AddVoterPassword', '8.0.0'),
('20260313222552_AddAdminUser', '8.0.0'),
('20260313223053_HashAdminPassword', '8.0.0'),
('20260313223556_AddAdminAuditLog', '8.0.0'),
('20260313233831_SeedVotersAndVotes', '8.0.0');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `adminauditlogs`
--
ALTER TABLE `adminauditlogs`
  ADD PRIMARY KEY (`Id`);

--
-- Indexes for table `adminusers`
--
ALTER TABLE `adminusers`
  ADD PRIMARY KEY (`Id`);

--
-- Indexes for table `candidates`
--
ALTER TABLE `candidates`
  ADD PRIMARY KEY (`Id`);

--
-- Indexes for table `voters`
--
ALTER TABLE `voters`
  ADD PRIMARY KEY (`Id`);

--
-- Indexes for table `votes`
--
ALTER TABLE `votes`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_Votes_CandidateId` (`CandidateId`),
  ADD KEY `IX_Votes_VoterId` (`VoterId`);

--
-- Indexes for table `__efmigrationshistory`
--
ALTER TABLE `__efmigrationshistory`
  ADD PRIMARY KEY (`MigrationId`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `adminauditlogs`
--
ALTER TABLE `adminauditlogs`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT for table `adminusers`
--
ALTER TABLE `adminusers`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;

--
-- AUTO_INCREMENT for table `candidates`
--
ALTER TABLE `candidates`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=8;

--
-- AUTO_INCREMENT for table `voters`
--
ALTER TABLE `voters`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=26;

--
-- AUTO_INCREMENT for table `votes`
--
ALTER TABLE `votes`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=47;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `votes`
--
ALTER TABLE `votes`
  ADD CONSTRAINT `FK_Votes_Candidates_CandidateId` FOREIGN KEY (`CandidateId`) REFERENCES `candidates` (`Id`) ON DELETE CASCADE,
  ADD CONSTRAINT `FK_Votes_Voters_VoterId` FOREIGN KEY (`VoterId`) REFERENCES `voters` (`Id`) ON DELETE SET NULL;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
